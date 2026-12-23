using System;
using System.Collections.Generic;
using Features.Inventory.Services;
using Features.Showcase.Configs;
using Features.Showcase.Data;
using Features.Showcase.Services;
using Features.Skins.Data;
using Features.Wallet.Services;
using NUnit.Framework;
using Shared.Economy;
using Shared.Identifiers;
using Shared.Tests.EditMode;

namespace Features.Showcase.Tests.EditMode
{
    public class ShowcaseServiceTests
    {
        private readonly DateTime _startTime = new DateTime(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);

        private ShowcaseConfig _config;
        private InventoryService _inventory;
        private SkinLockService _skinLockService;
        private SkinSellService _skinSellService;
        private FakeSkinsDatabaseService _skinsDatabase;
        private SoftCurrencyWallet _wallet;
        private FakeWallClock _clock;
        private ShowcaseService _service;
        private int _slotsChangedCount;

        [SetUp]
        public void SetUp()
        {
            _config = new ShowcaseConfigBuilder().Build();
            _inventory = new InventoryService();
            _skinLockService = new SkinLockService(_inventory);
            _wallet = new SoftCurrencyWallet();
            _skinSellService = new SkinSellService(_inventory, _wallet, _skinLockService);
            _skinsDatabase = new FakeSkinsDatabaseService();
            _clock = new FakeWallClock() { UtcNow = _startTime };
            _service = CreateService();
            _slotsChangedCount = 0;
            _service.SlotsChanged += SlotsChangedHandle;
        }

        [TearDown]
        public void TearDown()
        {
            _service.SlotsChanged -= SlotsChangedHandle;
            _service.Dispose();
            _skinLockService.Dispose();
            UnityEngine.Object.DestroyImmediate(_config);
        }

        private ShowcaseService CreateService()
        {
            return new ShowcaseService(_config, _inventory, _skinLockService, _skinSellService, _skinsDatabase, _wallet, _clock);
        }

        private void UseIncome(float factor, float priceExponent)
        {
            _service.SlotsChanged -= SlotsChangedHandle;
            _service.Dispose();
            UnityEngine.Object.DestroyImmediate(_config);

            _config = new ShowcaseConfigBuilder().WithIncome(factor, priceExponent).Build();
            _service = CreateService();
            _service.SlotsChanged += SlotsChangedHandle;
        }

        private void SlotsChangedHandle()
        {
            _slotsChangedCount++;
        }

        private Skin CreateSkin(float price, bool isStatTrak = false)
        {
            return new Skin(EntityIds.CreateUnique<SkinId>("TestSkin"), EntityIds.CreateUnique<SkinInstanceId>(SkinInstanceId.EntityName), 0.2f, MoneyMath.FromUnits(price), isStatTrak, false);
        }

        private Skin AddSkin(float price, bool isStatTrak = false)
        {
            var skin = CreateSkin(price, isStatTrak);
            _inventory.Add(skin);

            return skin;
        }

        private ShowcaseSnapshot CreateSnapshot(DateTime lastAccrualUtc, double bankCents, params ShowcaseSlotSnapshot[] slots)
        {
            return new ShowcaseSnapshot(0, 1, slots, bankCents, lastAccrualUtc);
        }

        private Skin RestoreHundredPerHour()
        {
            var skin = AddSkin(100f);
            _service.Restore(CreateSnapshot(_clock.UtcNow, 0d, new ShowcaseSlotSnapshot(skin.Id), new ShowcaseSlotSnapshot(null)));

            return skin;
        }

        private void AdvanceAndAccrue(double hours)
        {
            _clock.Advance(TimeSpan.FromHours(hours));
            _service.Accrue();
        }

        [Test]
        public void Constructor_Default_HasStartSlotsEmptyAndBankLevelOne()
        {
            Assert.AreEqual(2, _service.Slots.Count);

            foreach (var slot in _service.Slots)
            {
                Assert.IsTrue(slot.IsEmpty == true);
            }

            Assert.AreEqual(5, _service.MaxSlotsCount);
            Assert.AreEqual(1, _service.BankLevel);
            Assert.AreEqual(new Money(400), _service.BankCapacity);
        }

        [Test]
        public void Place_SkinInInventory_SlotFilledSkinLockedSlotsChangedRaised()
        {
            var skin = AddSkin(4f);

            _service.Place(0, skin);

            Assert.AreEqual(skin.Id, _service.Slots[0].SkinId);
            Assert.IsTrue(_service.TryGetSkin(0, out var placed) == true);
            Assert.AreSame(skin, placed);
            Assert.IsTrue(_skinLockService.IsLocked(skin.Id) == true);
            Assert.AreEqual(1, _slotsChangedCount);
        }

        [Test]
        public void Place_SkinFromOtherSlot_MovesSkin()
        {
            var skin = AddSkin(4f);
            _service.Place(0, skin);

            _service.Place(1, skin);

            Assert.IsTrue(_service.Slots[0].IsEmpty == true);
            Assert.AreEqual(skin.Id, _service.Slots[1].SkinId);
            Assert.IsTrue(_skinLockService.IsLocked(skin.Id) == true);
        }

        [Test]
        public void Place_OccupiedSlot_ReplacesAndUnlocksPrevious()
        {
            var previous = AddSkin(4f);
            var next = AddSkin(3f);
            _service.Place(0, previous);

            _service.Place(0, next);

            Assert.AreEqual(next.Id, _service.Slots[0].SkinId);
            Assert.IsTrue(_skinLockService.IsLocked(previous.Id) == false);
            Assert.IsTrue(_skinLockService.IsLocked(next.Id) == true);
        }

        [Test]
        public void Remove_FilledSlot_EmptyAndUnlocked()
        {
            var skin = AddSkin(4f);
            _service.Place(0, skin);
            _slotsChangedCount = 0;

            _service.Remove(0);

            Assert.IsTrue(_service.Slots[0].IsEmpty == true);
            Assert.IsTrue(_service.TryGetSkin(0, out _) == false);
            Assert.IsTrue(_skinLockService.IsLocked(skin.Id) == false);
            Assert.AreEqual(1, _slotsChangedCount);
        }

        [Test]
        public void GetSlotIncomePerHour_Skin_PriceTimesRate()
        {
            var skin = AddSkin(4f);
            _service.Place(0, skin);

            Assert.AreEqual(new Money(4), _service.GetSlotIncomePerHour(0));
        }

        [Test]
        public void GetSlotIncomePerHour_FactoryNewStatTrakKnife_MultipliesAll()
        {
            var knife = AddSkin(4f, true);
            _skinsDatabase.SetWear(knife.ConfigId, Wear.FactoryNew);
            _skinsDatabase.SetRarity(knife.ConfigId, Rarity.RareSpecial);
            var plain = AddSkin(4f);

            _service.Place(0, knife);
            _service.Place(1, plain);

            Assert.AreEqual(new Money(9), _service.GetSlotIncomePerHour(0));
            Assert.AreEqual(new Money(4), _service.GetSlotIncomePerHour(1));
            Assert.AreEqual(new Money(13), _service.IncomePerHour);
        }

        [Test]
        public void InventoryRemovesShowcasedSkin_SlotBecomesEmptyAndUnlocked()
        {
            var replaced = AddSkin(4f);
            var cleared = AddSkin(3f);
            _service.Place(0, replaced);
            _service.Place(1, cleared);
            _slotsChangedCount = 0;

            _inventory.Replace(new List<Skin>() { replaced }, new List<Skin>() { CreateSkin(8f) });

            Assert.IsTrue(_service.Slots[0].IsEmpty == true);
            Assert.IsTrue(_skinLockService.IsLocked(replaced.Id) == false);
            Assert.AreEqual(1, _slotsChangedCount);

            _inventory.Clear();

            Assert.IsTrue(_service.Slots[1].IsEmpty == true);
            Assert.IsTrue(_skinLockService.IsLocked(cleared.Id) == false);
            Assert.AreEqual(2, _slotsChangedCount);
            Assert.AreEqual(default(Money), _service.IncomePerHour);
        }

        [Test]
        public void InventoryRemovesOtherSkin_SlotsChangedNotRaised()
        {
            var showcased = AddSkin(4f);
            var other = AddSkin(3f);
            _service.Place(0, showcased);
            _slotsChangedCount = 0;

            _inventory.Remove(other);

            Assert.AreEqual(showcased.Id, _service.Slots[0].SkinId);
            Assert.AreEqual(0, _slotsChangedCount);
        }

        [Test]
        public void Reset_FilledState_StartSlotsEmptyUnlocked()
        {
            var first = AddSkin(4f);
            var second = AddSkin(3f);
            _service.Place(0, first);
            _service.Place(1, second);
            _slotsChangedCount = 0;

            _service.Reset();

            Assert.AreEqual(2, _service.Slots.Count);

            foreach (var slot in _service.Slots)
            {
                Assert.IsTrue(slot.IsEmpty == true);
            }

            Assert.IsTrue(_skinLockService.IsLocked(first.Id) == false);
            Assert.IsTrue(_skinLockService.IsLocked(second.Id) == false);
            Assert.AreEqual(1, _slotsChangedCount);
        }

        [Test]
        public void Accrue_TwoHours_AddsIncomeTimesHours()
        {
            RestoreHundredPerHour();

            AdvanceAndAccrue(2d);

            Assert.AreEqual(new Money(100), _service.IncomePerHour);
            Assert.AreEqual(new Money(200), _service.Bank);
        }

        [Test]
        public void Accrue_BeyondCapacity_ClampsToCapacityHours()
        {
            RestoreHundredPerHour();

            AdvanceAndAccrue(10d);

            Assert.AreEqual(new Money(400), _service.Bank);
            Assert.AreEqual(new Money(400), _service.BankCapacity);
        }

        [Test]
        public void Accrue_ClockMovedBack_AddsNothing()
        {
            RestoreHundredPerHour();

            AdvanceAndAccrue(-1d);

            Assert.AreEqual(default(Money), _service.Bank);

            AdvanceAndAccrue(1d);

            Assert.AreEqual(default(Money), _service.Bank);

            AdvanceAndAccrue(1d);

            Assert.AreEqual(new Money(100), _service.Bank);
        }

        [Test]
        public void IsBankBadgeVisible_EmptyBank_ReturnsFalse()
        {
            RestoreHundredPerHour();

            Assert.IsTrue(_service.IsBankBadgeVisible == false);
        }

        [Test]
        public void IsBankBadgeVisible_BankBelowShare_ReturnsFalse()
        {
            RestoreHundredPerHour();

            AdvanceAndAccrue(1d);

            Assert.IsTrue(_service.IsBankBadgeVisible == false);
        }

        [Test]
        public void IsBankBadgeVisible_BankAtShare_ReturnsTrue()
        {
            RestoreHundredPerHour();

            AdvanceAndAccrue(2d);

            Assert.IsTrue(_service.IsBankBadgeVisible == true);
        }

        [Test]
        public void Remove_FilledSlot_BankCapacityUnchanged()
        {
            RestoreHundredPerHour();
            AdvanceAndAccrue(1d);

            _service.Remove(0);

            Assert.AreEqual(new Money(400), _service.BankCapacity);
            Assert.IsTrue(_service.IsBankBadgeVisible == false);
        }

        [Test]
        public void Accrue_BankAboveCapacity_KeepsBankAndStopsGrowth()
        {
            var skin = AddSkin(100f);
            _service.Restore(CreateSnapshot(_clock.UtcNow, 1000d, new ShowcaseSlotSnapshot(skin.Id)));

            AdvanceAndAccrue(1d);

            Assert.AreEqual(new Money(1000), _service.Bank);
            Assert.AreEqual(new Money(1000), _service.Collect());
            Assert.AreEqual(new Money(1000), _wallet.Current);
            Assert.AreEqual(default(Money), _service.Bank);
        }

        [Test]
        public void Place_ChangesIncome_AccruesWithOldRateFirst()
        {
            RestoreHundredPerHour();
            var second = AddSkin(4f);
            _clock.Advance(TimeSpan.FromHours(1d));

            _service.Place(1, second);
            AdvanceAndAccrue(1d);

            Assert.AreEqual(new Money(204), _service.Bank);
        }

        [Test]
        public void Remove_ChangesIncome_AccruesWithOldRateFirst()
        {
            RestoreHundredPerHour();
            _clock.Advance(TimeSpan.FromHours(1d));

            _service.Remove(0);

            Assert.AreEqual(new Money(100), _service.Bank);
        }

        [Test]
        public void InventoryRemovesShowcasedSkin_AccruesWithOldRateFirst()
        {
            var skin = RestoreHundredPerHour();
            _clock.Advance(TimeSpan.FromHours(1d));

            _inventory.Clear();

            Assert.AreEqual(new Money(100), _service.Bank);
        }

        [Test]
        public void Collect_FractionalBank_AddsWholeCentsKeepsFraction()
        {
            var knife = AddSkin(4f, true);
            _skinsDatabase.SetWear(knife.ConfigId, Wear.FactoryNew);
            _skinsDatabase.SetRarity(knife.ConfigId, Rarity.RareSpecial);
            _service.Place(0, knife);
            _clock.Advance(TimeSpan.FromHours(1d));

            var collected = _service.Collect();

            Assert.AreEqual(new Money(9), collected);
            Assert.AreEqual(new Money(9), _wallet.Current);

            AdvanceAndAccrue(1d);

            Assert.AreEqual(new Money(9), _service.Bank);

            AdvanceAndAccrue(1d);

            Assert.AreEqual(new Money(19), _service.Bank);
        }

        [Test]
        public void Collect_EmptyBank_ReturnsZeroAndWalletUnchanged()
        {
            var walletChanges = 0;
            _wallet.Changed += (sender, delta, current) => walletChanges++;

            var collected = _service.Collect();

            Assert.AreEqual(default(Money), collected);
            Assert.AreEqual(0, walletChanges);
        }

        [Test]
        public void Accrue_LessThanWholeCent_BankChangedNotRaised()
        {
            RestoreHundredPerHour();
            var bankChanges = 0;
            _service.BankChanged += () => bankChanges++;

            AdvanceAndAccrue(0.005d);

            Assert.AreEqual(0, bankChanges);

            AdvanceAndAccrue(0.01d);

            Assert.AreEqual(1, bankChanges);
            Assert.AreEqual(new Money(1), _service.Bank);
        }

        [Test]
        public void Restore_UnknownSkinId_SlotEmpty()
        {
            var unknownId = EntityIds.CreateUnique<SkinInstanceId>(SkinInstanceId.EntityName);

            _service.Restore(CreateSnapshot(_clock.UtcNow, 0d, new ShowcaseSlotSnapshot(unknownId)));

            Assert.AreEqual(2, _service.Slots.Count);
            Assert.IsTrue(_service.Slots[0].IsEmpty == true);
            Assert.IsTrue(_service.Slots[1].IsEmpty == true);
        }

        [Test]
        public void Restore_LongOffline_AccruesUpToCapacity()
        {
            var skin = AddSkin(100f);

            _service.Restore(CreateSnapshot(_clock.UtcNow - TimeSpan.FromDays(7d), 0d, new ShowcaseSlotSnapshot(skin.Id)));

            Assert.AreEqual(new Money(400), _service.BankCapacity);
            Assert.AreEqual(_service.BankCapacity, _service.Bank);
        }

        [Test]
        public void Restore_SameSkinInTwoSlots_SecondSlotEmpty()
        {
            var skin = AddSkin(4f);

            _service.Restore(CreateSnapshot(_clock.UtcNow, 0d, new ShowcaseSlotSnapshot(skin.Id), new ShowcaseSlotSnapshot(skin.Id)));

            Assert.AreEqual(skin.Id, _service.Slots[0].SkinId);
            Assert.IsTrue(_service.Slots[1].IsEmpty == true);
            Assert.IsTrue(_skinLockService.IsLocked(skin.Id) == true);
        }

        [Test]
        public void Restore_OutOfRangeValues_Clamped()
        {
            var slots = new List<ShowcaseSlotSnapshot>();

            for (var index = 0; index < 8; index++)
            {
                slots.Add(new ShowcaseSlotSnapshot(null));
            }

            _service.Restore(new ShowcaseSnapshot(10, 99, slots, -50d, _clock.UtcNow));

            Assert.AreEqual(5, _service.Slots.Count);
            Assert.AreEqual(3, _service.BankLevel);
            Assert.AreEqual(default(Money), _service.Bank);
        }

        [Test]
        public void Restore_PreviouslyPlacedSkin_UnlockedAndEventsRaised()
        {
            var previous = AddSkin(4f);
            _service.Place(0, previous);
            _slotsChangedCount = 0;
            var bankChanges = 0;
            _service.BankChanged += () => bankChanges++;

            _service.Restore(CreateSnapshot(_clock.UtcNow, 0d));

            Assert.IsTrue(_skinLockService.IsLocked(previous.Id) == false);
            Assert.IsTrue(_service.Slots[0].IsEmpty == true);
            Assert.AreEqual(1, _slotsChangedCount);
            Assert.AreEqual(1, bankChanges);
        }

        [Test]
        public void CreateSnapshot_ThenRestoreInNewService_SameState()
        {
            var skin = AddSkin(100f);
            _service.Restore(new ShowcaseSnapshot(1, 2, new List<ShowcaseSlotSnapshot>() { new ShowcaseSlotSnapshot(null), new ShowcaseSlotSnapshot(skin.Id), new ShowcaseSlotSnapshot(null) }, 12.5d, _clock.UtcNow));
            AdvanceAndAccrue(1d);

            var snapshot = _service.CreateSnapshot();
            var restored = CreateService();
            restored.Restore(snapshot);
            var restoredSnapshot = restored.CreateSnapshot();
            restored.Dispose();

            Assert.AreEqual(1, restoredSnapshot.PurchasedSlots);
            Assert.AreEqual(2, restoredSnapshot.BankLevel);
            Assert.AreEqual(snapshot.Slots.Count, restoredSnapshot.Slots.Count);

            for (var index = 0; index < snapshot.Slots.Count; index++)
            {
                Assert.AreEqual(snapshot.Slots[index].SkinId, restoredSnapshot.Slots[index].SkinId);
            }

            Assert.AreEqual(112.5d, restoredSnapshot.BankCents, 0.0001d);
            Assert.AreEqual(_clock.UtcNow, restoredSnapshot.LastAccrualUtc);
        }

        [Test]
        public void Reset_FilledBank_BankZeroAndClockNow()
        {
            RestoreHundredPerHour();
            AdvanceAndAccrue(2d);

            _service.Reset();

            Assert.AreEqual(default(Money), _service.Bank);
            Assert.AreEqual(_clock.UtcNow, _service.CreateSnapshot().LastAccrualUtc);
        }

        [Test]
        public void TryBuySlot_EnoughMoney_Spends500AndAddsEmptySlot()
        {
            _wallet.Add(MoneyMath.FromUnits(600f));

            var bought = _service.TryBuySlot();

            Assert.IsTrue(bought == true);
            Assert.AreEqual(MoneyMath.FromUnits(100f), _wallet.Current);
            Assert.AreEqual(3, _service.Slots.Count);
            Assert.IsTrue(_service.Slots[2].IsEmpty == true);
            Assert.AreEqual(1, _slotsChangedCount);
            Assert.IsTrue(_service.TryGetNextSlotPrice(out var nextPrice) == true);
            Assert.AreEqual(MoneyMath.FromUnits(2500f), nextPrice);
        }

        [Test]
        public void TryBuySlot_NotEnoughMoney_ReturnsFalseNothingChanged()
        {
            _wallet.Add(MoneyMath.FromUnits(499.99f));

            var bought = _service.TryBuySlot();

            Assert.IsTrue(bought == false);
            Assert.AreEqual(MoneyMath.FromUnits(499.99f), _wallet.Current);
            Assert.AreEqual(2, _service.Slots.Count);
            Assert.AreEqual(0, _slotsChangedCount);
        }

        [Test]
        public void TryGetNextSlotPrice_AllBought_ReturnsFalse()
        {
            _wallet.Add(MoneyMath.FromUnits(13000f));

            _service.TryBuySlot();
            _service.TryBuySlot();
            _service.TryBuySlot();

            Assert.AreEqual(5, _service.Slots.Count);
            Assert.AreEqual(default(Money), _wallet.Current);
            Assert.IsTrue(_service.TryGetNextSlotPrice(out _) == false);
            Assert.IsTrue(_service.TryBuySlot() == false);
        }


        [TestCase(100f, 100)]
        [TestCase(10000f, 1000)]
        public void GetIncomePerHour_HalfExponent_GrowsAsSquareRoot(float price, int expectedCents)
        {
            UseIncome(0.1f, 0.5f);

            Assert.AreEqual(new Money(expectedCents), _service.GetIncomePerHour(CreateSkin(price)));
        }

        [Test]
        public void GetIncomePerHour_FreeSkin_ReturnsZero()
        {
            UseIncome(0.06f, 0.7f);

            Assert.AreEqual(default(Money), _service.GetIncomePerHour(CreateSkin(0f)));
        }

        [Test]
        public void GetSlotIncomePerHour_ExpensiveSkin_NotCapped()
        {
            var skin = AddSkin(10000f);

            _service.Place(0, skin);

            Assert.AreEqual(new Money(10000), _service.GetSlotIncomePerHour(0));
            Assert.AreEqual(new Money(10000), _service.GetIncomePerHour(skin));
        }

        [Test]
        public void TryUpgradeBank_EnoughMoney_SpendsAndRaisesCapacity()
        {
            _wallet.Add(MoneyMath.FromUnits(20f));
            var bankChanges = 0;
            _service.BankChanged += () => bankChanges++;

            var upgraded = _service.TryUpgradeBank();

            Assert.IsTrue(upgraded == true);
            Assert.AreEqual(2, _service.BankLevel);
            Assert.AreEqual(new Money(1000), _service.BankCapacity);
            Assert.AreEqual(MoneyMath.FromUnits(5f), _wallet.Current);
            Assert.AreEqual(1, bankChanges);
        }

        [Test]
        public void TryUpgradeBank_NotEnoughMoney_ReturnsFalseNothingChanged()
        {
            _wallet.Add(MoneyMath.FromUnits(10f));

            var upgraded = _service.TryUpgradeBank();

            Assert.IsTrue(upgraded == false);
            Assert.AreEqual(1, _service.BankLevel);
            Assert.AreEqual(MoneyMath.FromUnits(10f), _wallet.Current);
        }

        [Test]
        public void TryUpgradeBank_MaxLevel_ReturnsFalse()
        {
            _wallet.Add(MoneyMath.FromUnits(1000f));
            _service.TryUpgradeBank();
            _service.TryUpgradeBank();

            Assert.IsTrue(_service.TryGetNextBankLevel(out _) == false);
            Assert.IsTrue(_service.TryUpgradeBank() == false);
            Assert.AreEqual(3, _service.BankLevel);
            Assert.AreEqual(MoneyMath.FromUnits(905f), _wallet.Current);
        }

        [Test]
        public void TryGetNextBankLevel_LevelOne_ReturnsSecondLevel()
        {
            Assert.IsTrue(_service.TryGetNextBankLevel(out var level) == true);
            Assert.AreEqual(MoneyMath.FromUnits(10f), level.Capacity);
            Assert.AreEqual(MoneyMath.FromUnits(15f), level.UpgradeCost);
        }

        [Test]
        public void TryUpgradeBank_FullBank_ContinuesGrowingToNewCapacity()
        {
            RestoreHundredPerHour();
            AdvanceAndAccrue(10d);
            _wallet.Add(MoneyMath.FromUnits(15f));

            _service.TryUpgradeBank();
            AdvanceAndAccrue(10d);

            Assert.AreEqual(new Money(1000), _service.Bank);
        }

        [Test]
        public void Reset_UpgradedBank_LevelOne()
        {
            _wallet.Add(MoneyMath.FromUnits(15f));
            _service.TryUpgradeBank();

            _service.Reset();

            Assert.AreEqual(1, _service.BankLevel);
        }
    }
}
