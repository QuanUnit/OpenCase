using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Features.Saves.Migrations;
using Features.Saves.Services;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Features.Saves.Tests.EditMode
{
    public class SaveServiceTests
    {
        private const string ValidSave = "{\"Version\":1,\"Wallet\":{\"BalanceCents\":3}}";

        private FakeSaveStorage _storage;
        private FakeSaveSection _section;

        [SetUp]
        public void SetUp()
        {
            _storage = new FakeSaveStorage();
            _section = new FakeSaveSection();
        }

        [Test]
        public void Load_NoCandidates_ReturnsNull()
        {
            var service = CreateService();

            var data = service.Load().GetAwaiter().GetResult();

            Assert.IsNull(data);
        }

        [Test]
        public void Load_ValidMain_ReturnsData()
        {
            _storage.Candidates.Add(ValidSave);
            var service = CreateService();

            var data = service.Load().GetAwaiter().GetResult();

            Assert.AreEqual(3L, data.Wallet.BalanceCents);
        }

        [Test]
        public void Load_BrokenMain_FallsBackToBackup()
        {
            LogAssert.Expect(LogType.Error, new Regex("Save candidate 0"));
            _storage.Candidates.Add("{oops");
            _storage.Candidates.Add(ValidSave);
            var service = CreateService();

            var data = service.Load().GetAwaiter().GetResult();

            Assert.AreEqual(3L, data.Wallet.BalanceCents);
        }

        [Test]
        public void Load_AllBroken_ReturnsNull()
        {
            LogAssert.Expect(LogType.Error, new Regex("Save candidate 0"));
            LogAssert.Expect(LogType.Error, new Regex("Save candidate 1"));
            _storage.Candidates.Add("{");
            _storage.Candidates.Add("]");
            var service = CreateService();

            var data = service.Load().GetAwaiter().GetResult();

            Assert.IsNull(data);
        }

        [Test]
        public void Load_NewerVersion_SkipsCandidate()
        {
            LogAssert.Expect(LogType.Error, new Regex("Save candidate 0"));
            _storage.Candidates.Add("{\"Version\":2}");
            _storage.Candidates.Add(ValidSave);
            var service = CreateService();

            var data = service.Load().GetAwaiter().GetResult();

            Assert.AreEqual(3L, data.Wallet.BalanceCents);
        }

        [Test]
        public void Load_StorageThrows_ReturnsNull()
        {
            LogAssert.Expect(LogType.Error, new Regex("Save storage load failed"));
            _storage.LoadException = new IOException("disk");
            var service = CreateService();

            var data = service.Load().GetAwaiter().GetResult();

            Assert.IsNull(data);
        }

        [Test]
        public void Load_OldVersion_AppliesMigration()
        {
            var migration = new FakeMigration(0, save => save["Wallet"] = JObject.Parse("{\"BalanceCents\":9}"));
            _storage.Candidates.Add("{\"Version\":0}");
            var service = CreateService(migration);

            var data = service.Load().GetAwaiter().GetResult();

            Assert.AreEqual(9L, data.Wallet.BalanceCents);
        }

        [Test]
        public void Save_WritesCurrentVersionAndSections()
        {
            _section.BalanceCents = 4L;
            var service = CreateService();

            service.Save().GetAwaiter().GetResult();

            var saved = JObject.Parse(_storage.SavedJson);
            Assert.AreEqual(SaveFormat.CurrentVersion, saved[SaveFormat.VersionField].Value<int>());
            Assert.AreEqual(4L, saved["Wallet"]["BalanceCents"].Value<long>());
        }

        [Test]
        public void Apply_CallsEveryReader()
        {
            var second = new FakeSaveSection();
            var service = new SaveService(
                _storage,
                new SaveMigrator(new List<ISaveMigration>()),
                new List<ISaveReader> { _section, second },
                new List<ISaveWriter>());
            var data = new Features.Saves.Data.GameSaveData
            {
                Wallet = new Features.Saves.Data.WalletSaveData()
            };

            service.Apply(data);

            Assert.AreEqual(1, _section.ReadCount);
            Assert.AreEqual(1, second.ReadCount);
        }

        [Test]
        public void Delete_CallsStorageDelete()
        {
            var service = CreateService();

            service.Delete().GetAwaiter().GetResult();

            Assert.AreEqual(1, _storage.DeleteCount);
        }

        private SaveService CreateService(params ISaveMigration[] migrations)
        {
            return new SaveService(
                _storage,
                new SaveMigrator(new List<ISaveMigration>(migrations)),
                new List<ISaveReader> { _section },
                new List<ISaveWriter> { _section });
        }
    }
}
