using System;
using System.IO;
using Features.Saves.Configs;
using Features.Saves.Storage;
using NUnit.Framework;

namespace Features.Saves.Tests.EditMode
{
    public class FileSaveStorageTests
    {
        private string _directory;
        private SaveConfig _config;
        private FileSaveStorage _storage;

        [SetUp]
        public void SetUp()
        {
            _directory = Path.Combine(Path.GetTempPath(), "OpenCaseSaveTests", Guid.NewGuid().ToString());
            _config = new SaveConfigBuilder().Build();
            _storage = new FileSaveStorage(_config, _directory);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_directory) == true)
            {
                Directory.Delete(_directory, true);
            }

            UnityEngine.Object.DestroyImmediate(_config);
        }

        [Test]
        public void Load_NoFiles_ReturnsEmpty()
        {
            var result = _storage.Load().GetAwaiter().GetResult();

            Assert.AreEqual(0, result.Count);
        }

        [Test]
        public void Save_First_CreatesMainOnly()
        {
            _storage.Save("a").GetAwaiter().GetResult();

            var result = _storage.Load().GetAwaiter().GetResult();

            CollectionAssert.AreEqual(new[] { "a" }, result);
            Assert.IsFalse(File.Exists(Path.Combine(_directory, _config.TemporaryFileName)));
            Assert.IsFalse(File.Exists(Path.Combine(_directory, _config.BackupFileName)));
        }

        [Test]
        public void Save_Second_MovesPreviousToBackup()
        {
            _storage.Save("a").GetAwaiter().GetResult();
            _storage.Save("b").GetAwaiter().GetResult();

            var result = _storage.Load().GetAwaiter().GetResult();

            CollectionAssert.AreEqual(new[] { "b", "a" }, result);
        }

        [Test]
        public void Save_Third_KeepsOnlyPreviousInBackup()
        {
            _storage.Save("a").GetAwaiter().GetResult();
            _storage.Save("b").GetAwaiter().GetResult();
            _storage.Save("c").GetAwaiter().GetResult();

            var result = _storage.Load().GetAwaiter().GetResult();

            CollectionAssert.AreEqual(new[] { "c", "b" }, result);
        }

        [Test]
        public void Load_MainMissingTmpPresent_ReturnsBackupOnly()
        {
            Directory.CreateDirectory(_directory);
            File.WriteAllText(Path.Combine(_directory, _config.BackupFileName), "a");
            File.WriteAllText(Path.Combine(_directory, _config.TemporaryFileName), "x");

            var result = _storage.Load().GetAwaiter().GetResult();

            CollectionAssert.AreEqual(new[] { "a" }, result);
        }

        [Test]
        public void Save_MainMissingBackupPresent_KeepsBackup()
        {
            Directory.CreateDirectory(_directory);
            File.WriteAllText(Path.Combine(_directory, _config.BackupFileName), "a");

            _storage.Save("c").GetAwaiter().GetResult();

            var result = _storage.Load().GetAwaiter().GetResult();

            CollectionAssert.AreEqual(new[] { "c", "a" }, result);
        }

        [Test]
        public void Save_StaleTemporaryPresent_OverwritesIt()
        {
            Directory.CreateDirectory(_directory);
            File.WriteAllText(Path.Combine(_directory, _config.TemporaryFileName), "stale");

            _storage.Save("a").GetAwaiter().GetResult();

            var result = _storage.Load().GetAwaiter().GetResult();

            CollectionAssert.AreEqual(new[] { "a" }, result);
            Assert.IsFalse(File.Exists(Path.Combine(_directory, _config.TemporaryFileName)));
        }

        [Test]
        public void Delete_RemovesAllThreeFiles()
        {
            Directory.CreateDirectory(_directory);
            File.WriteAllText(Path.Combine(_directory, _config.MainFileName), "a");
            File.WriteAllText(Path.Combine(_directory, _config.BackupFileName), "b");
            File.WriteAllText(Path.Combine(_directory, _config.TemporaryFileName), "c");

            _storage.Delete().GetAwaiter().GetResult();

            Assert.IsFalse(File.Exists(Path.Combine(_directory, _config.MainFileName)));
            Assert.IsFalse(File.Exists(Path.Combine(_directory, _config.BackupFileName)));
            Assert.IsFalse(File.Exists(Path.Combine(_directory, _config.TemporaryFileName)));
        }
    }
}
