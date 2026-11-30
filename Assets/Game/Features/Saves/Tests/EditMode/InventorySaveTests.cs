using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Features.Inventory.Services;
using Features.Saves.Data;
using Features.Saves.Services;
using Features.Saves.Services.Sections;
using Features.Skins.Configs;
using Features.Skins.Data;
using NUnit.Framework;
using Shared.Economy;
using UnityEngine;
using UnityEngine.TestTools;

namespace Features.Saves.Tests.EditMode
{
    public class InventorySaveTests
    {
        private InventoryService _inventory;
        private FakeSkinsDatabaseService _database;
        private InventorySave _save;
        private List<SkinConfig> _configs;

        [SetUp]
        public void SetUp()
        {
            _configs = new List<SkinConfig>();
            _inventory = new InventoryService();
            _database = new FakeSkinsDatabaseService();
            _database.Register(CreateConfig("AK47_Redline"));
            _database.Register(CreateConfig("AWP_Asiimov"));
            _save = new InventorySave(_inventory, _database, new FakeSkinFactory());
        }

        [TearDown]
        public void TearDown()
        {
            _save.Dispose();

            foreach (var config in _configs)
            {
                Object.DestroyImmediate(config);
            }
        }

        [Test]
        public void Write_StoresSkinFieldsWithoutPrice()
        {
            _inventory.Add(new Skin(new SkinId("AK47_Redline"), new SkinInstanceId("i1"), 0.1f, new Money(5000), true, false));
            _inventory.Add(new Skin(new SkinId("AWP_Asiimov"), new SkinInstanceId("i2"), 0.9f, new Money(7000), false, true));
            var data = new GameSaveData();

            _save.Write(data);

            Assert.AreEqual(2, data.Inventory.Skins.Count);

            var first = data.Inventory.Skins.Single(record => record.InstanceId == "i1");
            Assert.AreEqual("AK47_Redline", first.ConfigId);
            Assert.AreEqual(0.1f, first.FloatValue);
            Assert.IsTrue(first.IsStatTrak == true);
            Assert.IsTrue(first.IsSouvenir == false);

            var second = data.Inventory.Skins.Single(record => record.InstanceId == "i2");
            Assert.AreEqual("AWP_Asiimov", second.ConfigId);
            Assert.AreEqual(0.9f, second.FloatValue);
            Assert.IsTrue(second.IsStatTrak == false);
            Assert.IsTrue(second.IsSouvenir == true);
        }

        [Test]
        public void Read_ReplacesInventory()
        {
            _inventory.Add(new Skin(new SkinId("AK47_Redline"), new SkinInstanceId("a"), 0.1f, new Money(100), false, false));
            var data = new GameSaveData
            {
                Inventory = new InventorySaveData
                {
                    Skins = new List<SkinSaveData>
                    {
                        CreateRecord("AK47_Redline", "b"),
                        CreateRecord("AWP_Asiimov", "c")
                    }
                }
            };

            _save.Read(data);

            var ids = _inventory.AllSkins.Select(skin => skin.Id.Value).OrderBy(value => value).ToList();
            CollectionAssert.AreEqual(new[] { "b", "c" }, ids);
        }

        [Test]
        public void Read_UnknownConfigId_SkipsOnlyThatSkin()
        {
            LogAssert.Expect(LogType.Warning, new Regex("Missing_Skin"));
            var data = new GameSaveData
            {
                Inventory = new InventorySaveData
                {
                    Skins = new List<SkinSaveData>
                    {
                        CreateRecord("AK47_Redline", "a"),
                        CreateRecord("Missing_Skin", "b")
                    }
                }
            };

            _save.Read(data);

            Assert.AreEqual(1, _inventory.AllSkins.Count());
            Assert.AreEqual("a", _inventory.AllSkins.Single().Id.Value);
        }

        [Test]
        public void Read_DuplicateInstanceId_SkipsDuplicate()
        {
            LogAssert.Expect(LogType.Warning, new Regex("duplicate"));
            var data = new GameSaveData
            {
                Inventory = new InventorySaveData
                {
                    Skins = new List<SkinSaveData>
                    {
                        CreateRecord("AK47_Redline", "a"),
                        CreateRecord("AWP_Asiimov", "a"),
                        CreateRecord("AWP_Asiimov", "b")
                    }
                }
            };

            _save.Read(data);

            var ids = _inventory.AllSkins.Select(skin => skin.Id.Value).OrderBy(value => value).ToList();
            CollectionAssert.AreEqual(new[] { "a", "b" }, ids);
        }

        [Test]
        public void Read_NullRecord_Skipped()
        {
            LogAssert.Expect(LogType.Warning, new Regex("null skin record"));
            var data = new GameSaveData
            {
                Inventory = new InventorySaveData
                {
                    Skins = new List<SkinSaveData> { null, CreateRecord("AK47_Redline", "a") }
                }
            };

            _save.Read(data);

            Assert.AreEqual("a", _inventory.AllSkins.Single().Id.Value);
        }

        [Test]
        public void Read_EmptyInstanceId_Skipped()
        {
            LogAssert.Expect(LogType.Warning, new Regex("empty instance id"));
            LogAssert.Expect(LogType.Warning, new Regex("empty instance id"));
            var data = new GameSaveData
            {
                Inventory = new InventorySaveData
                {
                    Skins = new List<SkinSaveData>
                    {
                        CreateRecord("AK47_Redline", null),
                        CreateRecord("AK47_Redline", ""),
                        CreateRecord("AWP_Asiimov", "b")
                    }
                }
            };

            _save.Read(data);

            Assert.AreEqual("b", _inventory.AllSkins.Single().Id.Value);
        }

        [Test]
        public void Read_NullSection_DoesNotTouchInventory()
        {
            _inventory.Add(new Skin(new SkinId("AK47_Redline"), new SkinInstanceId("a"), 0.1f, new Money(100), false, false));
            var data = new GameSaveData { Inventory = null };

            _save.Read(data);

            Assert.AreEqual(1, _inventory.AllSkins.Count());
        }

        [Test]
        public void Read_LegacyAndShortInstanceIds_BothRestoredAndWritten()
        {
            var legacyId = "6318af7f6cbd45e4aa9f09f084d479d7";
            var shortId = "kF3x9QwZ2EyB7mPq1AaBcD";
            var data = new GameSaveData
            {
                Inventory = new InventorySaveData
                {
                    Skins = new List<SkinSaveData>
                    {
                        CreateRecord("AK47_Redline", legacyId),
                        CreateRecord("AWP_Asiimov", shortId)
                    }
                }
            };

            _save.Read(data);
            var written = new GameSaveData();
            _save.Write(written);

            var ids = written.Inventory.Skins.Select(record => record.InstanceId).OrderBy(value => value).ToList();
            CollectionAssert.AreEquivalent(new[] { legacyId, shortId }, ids);
        }

        [Test]
        public void InventoryAdd_RaisesImmediateChange()
        {
            var urgencies = new List<SaveUrgency>();
            _save.Changed += urgency => urgencies.Add(urgency);

            _inventory.Add(new Skin(new SkinId("AK47_Redline"), new SkinInstanceId("a"), 0.1f, new Money(100), false, false));

            CollectionAssert.AreEqual(new[] { SaveUrgency.Immediate }, urgencies);
        }

        [Test]
        public void InventoryAdd_RaisesChanged()
        {
            var count = 0;
            _save.Changed += urgency => count++;

            _inventory.Add(new Skin(new SkinId("AK47_Redline"), new SkinInstanceId("a"), 0.1f, new Money(100), false, false));

            Assert.AreEqual(1, count);
        }

        private SkinConfig CreateConfig(string id)
        {
            var config = ScriptableObject.CreateInstance<SkinConfig>();
            config.Id = new SkinId(id);
            _configs.Add(config);
            return config;
        }

        private SkinSaveData CreateRecord(string configId, string instanceId)
        {
            return new SkinSaveData
            {
                ConfigId = configId,
                InstanceId = instanceId,
                FloatValue = 0.5f
            };
        }
    }
}
