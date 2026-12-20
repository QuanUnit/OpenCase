using System;
using System.Collections.Generic;
using Features.Inventory.Services;
using Features.Saves.Data;
using Features.Saves.Services;
using Features.Saves.Services.Sections;
using Features.Showcase.Configs;
using Features.Showcase.Data;
using Features.Showcase.Services;
using Features.Skins.Data;
using Features.Wallet.Services;
using NUnit.Framework;
using Shared.Economy;
using Shared.Tests.EditMode;
using ShowcaseConfigBuilder = Features.Showcase.Tests.EditMode.ShowcaseConfigBuilder;
using ShowcaseSkinsDatabaseService = Features.Showcase.Tests.EditMode.FakeSkinsDatabaseService;

namespace Features.Saves.Tests.EditMode
{
    public class ShowcaseSaveTests
    {
        private readonly DateTime _time = new DateTime(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);

        private ShowcaseConfig _config;
        private FakeWallClock _clock;
        private InventoryService _inventory;
        private SkinLockService _skinLockService;
        private ShowcaseService _service;
        private ShowcaseSave _save;
        private readonly List<IDisposable> _disposables = new List<IDisposable>();

        [SetUp]
        public void SetUp()
        {
            _config = new ShowcaseConfigBuilder().Build();
            _clock = new FakeWallClock() { UtcNow = _time };
            _inventory = new InventoryService();
            _skinLockService = new SkinLockService(_inventory);
            _service = CreateService(_inventory, _skinLockService);
            _save = new ShowcaseSave(_service);
            _disposables.Add(_skinLockService);
            _disposables.Add(_save);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var disposable in _disposables)
            {
                disposable.Dispose();
            }

            _disposables.Clear();
            UnityEngine.Object.DestroyImmediate(_config);
        }

        private ShowcaseService CreateService(InventoryService inventory, SkinLockService skinLockService)
        {
            var wallet = new SoftCurrencyWallet();
            var service = new ShowcaseService(_config, inventory, skinLockService, new SkinSellService(inventory, wallet, skinLockService), new ShowcaseSkinsDatabaseService(), wallet, _clock);
            _disposables.Add(service);

            return service;
        }

        private Skin CreateSkin(string instanceId)
        {
            return new Skin(new SkinId("AK47_Redline"), new SkinInstanceId(instanceId), 0.2f, new Money(10000), false, false);
        }

        private void FillShowcase()
        {
            _inventory.Add(CreateSkin("i1"));

            var slots = new List<ShowcaseSlotSnapshot>()
            {
                new ShowcaseSlotSnapshot(new SkinInstanceId("i1")),
                new ShowcaseSlotSnapshot(null),
                new ShowcaseSlotSnapshot(null),
            };

            _service.Restore(new ShowcaseSnapshot(1, 2, slots, 12.5d, _time));
        }

        [Test]
        public void Write_FilledShowcase_WritesSlotsBankLevelBankAndTime()
        {
            FillShowcase();
            var data = new GameSaveData();

            _save.Write(data);

            Assert.AreEqual(1, data.Showcase.PurchasedSlots);
            Assert.AreEqual(2, data.Showcase.BankLevel);
            Assert.AreEqual(3, data.Showcase.Slots.Count);
            Assert.AreEqual("i1", data.Showcase.Slots[0].SkinInstanceId);
            Assert.AreEqual(string.Empty, data.Showcase.Slots[1].SkinInstanceId);
            Assert.AreEqual(12.5d, data.Showcase.BankCents, 0.0001d);
            Assert.AreEqual(_time.Ticks, data.Showcase.LastAccrualUtcTicks);
        }

        [Test]
        public void WriteThenRead_RestoresSameState()
        {
            FillShowcase();
            var data = new GameSaveData();
            _save.Write(data);
            var inventory = new InventoryService();
            inventory.Add(CreateSkin("i1"));
            var skinLockService = new SkinLockService(inventory);
            _disposables.Add(skinLockService);
            var restoredService = CreateService(inventory, skinLockService);
            var restoredSave = new ShowcaseSave(restoredService);
            _disposables.Add(restoredSave);

            restoredSave.Read(data);

            var expected = _service.CreateSnapshot();
            var actual = restoredService.CreateSnapshot();
            Assert.AreEqual(expected.PurchasedSlots, actual.PurchasedSlots);
            Assert.AreEqual(expected.BankLevel, actual.BankLevel);
            Assert.AreEqual(expected.Slots.Count, actual.Slots.Count);

            for (var index = 0; index < expected.Slots.Count; index++)
            {
                Assert.AreEqual(expected.Slots[index].SkinId, actual.Slots[index].SkinId);
            }

            Assert.AreEqual(expected.BankCents, actual.BankCents, 0.0001d);
            Assert.AreEqual(expected.LastAccrualUtc, actual.LastAccrualUtc);
            Assert.AreEqual(DateTimeKind.Utc, actual.LastAccrualUtc.Kind);
            Assert.IsTrue(skinLockService.IsLocked(new SkinInstanceId("i1")) == true);
        }

        [Test]
        public void Read_NullSection_ResetsShowcase()
        {
            FillShowcase();

            _save.Read(new GameSaveData());

            Assert.AreEqual(2, _service.Slots.Count);
            Assert.IsTrue(_service.Slots[0].IsEmpty == true);
            Assert.AreEqual(1, _service.BankLevel);
            Assert.AreEqual(default(Money), _service.Bank);
        }

        [Test]
        public void Read_MoreSlotsThanAllowed_IgnoresExtra()
        {
            var slots = new List<ShowcaseSlotSaveData>();

            for (var index = 0; index < 6; index++)
            {
                slots.Add(new ShowcaseSlotSaveData() { SkinInstanceId = string.Empty });
            }

            var data = new GameSaveData() { Showcase = new ShowcaseSaveData() { PurchasedSlots = 0, Slots = slots, LastAccrualUtcTicks = _time.Ticks } };

            _save.Read(data);

            Assert.AreEqual(2, _service.Slots.Count);
        }

        [Test]
        public void Read_NullSlotsAndRecords_EmptySlots()
        {
            var data = new GameSaveData() { Showcase = new ShowcaseSaveData() { PurchasedSlots = 1, Slots = new List<ShowcaseSlotSaveData>() { null }, LastAccrualUtcTicks = _time.Ticks } };

            _save.Read(data);

            Assert.AreEqual(3, _service.Slots.Count);
            Assert.AreEqual(1, _service.BankLevel);
            Assert.IsTrue(_service.Slots[0].IsEmpty == true);

            data.Showcase.Slots = null;

            _save.Read(data);

            Assert.AreEqual(3, _service.Slots.Count);
        }

        [Test]
        public void Read_InvalidTicks_DoesNotThrow()
        {
            var data = new GameSaveData() { Showcase = new ShowcaseSaveData() { Slots = new List<ShowcaseSlotSaveData>(), LastAccrualUtcTicks = -5L } };

            Assert.DoesNotThrow(() => _save.Read(data));
            Assert.AreEqual(2, _service.Slots.Count);
        }

        [Test]
        public void SlotsChanged_RaisesImmediate()
        {
            var urgencies = new List<SaveUrgency>();
            _save.Changed += urgencies.Add;
            _inventory.Add(CreateSkin("i1"));

            _service.Place(0, _inventory.Get(new SkinInstanceId("i1")));

            CollectionAssert.AreEqual(new[] { SaveUrgency.Immediate }, urgencies);
        }

        [Test]
        public void BankChanged_RaisesRegular()
        {
            _inventory.Add(CreateSkin("i1"));
            _service.Place(0, _inventory.Get(new SkinInstanceId("i1")));
            var urgencies = new List<SaveUrgency>();
            _save.Changed += urgencies.Add;
            _clock.Advance(TimeSpan.FromHours(1d));

            _service.Accrue();

            CollectionAssert.AreEqual(new[] { SaveUrgency.Regular }, urgencies);
        }
    }
}
