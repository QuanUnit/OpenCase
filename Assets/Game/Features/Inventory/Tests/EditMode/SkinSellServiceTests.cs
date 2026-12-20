using System.Collections.Generic;
using Features.Inventory.Data;
using Features.Inventory.Services;
using Features.Skins.Data;
using Features.Wallet.Services;
using NUnit.Framework;
using Shared.Economy;
using Shared.UI.Effects;
using Shared.Identifiers;

namespace Features.Inventory.Tests.EditMode
{
    public class SkinSellServiceTests
    {
        private InventoryService _inventory;
        private SoftCurrencyWallet _wallet;
        private SkinLockService _skinLockService;
        private SkinSellService _service;

        [SetUp]
        public void SetUp()
        {
            _inventory = new InventoryService();
            _wallet = new SoftCurrencyWallet();
            _skinLockService = new SkinLockService(_inventory);
            _service = new SkinSellService(_inventory, _wallet, _skinLockService);
        }

        [TearDown]
        public void TearDown()
        {
            _skinLockService.Dispose();
        }

        private Skin CreateSkin(float price)
        {
            return new Skin(EntityIds.CreateUnique<SkinId>("TestSkin"), EntityIds.CreateUnique<SkinInstanceId>(SkinInstanceId.EntityName), 0.1f, MoneyMath.FromUnits(price), false, false);
        }

        private int ParseDisplayedCents(string displayed)
        {
            var digits = displayed
                .Replace(NumberCounterFormatter.MoneyPostfix, string.Empty)
                .Replace(".", string.Empty);

            return int.Parse(digits);
        }

        private Skin AddSkin(float price)
        {
            var skin = CreateSkin(price);
            _inventory.Add(skin);

            return skin;
        }

        [Test]
        public void Sell_SkinInInventory_RemovesSkinAndAddsRoundedPrice()
        {
            var skin = AddSkin(12.346f);

            var amount = _service.Sell(skin);

            Assert.AreEqual(new Money(1235), amount);
            Assert.AreEqual(new Money(1235), _wallet.Current);
            Assert.IsTrue(_inventory.TryGet(skin.Id, out _) == false);
        }

        [Test]
        public void Sell_SkinNotInInventory_ReturnsZeroAndKeepsWallet()
        {
            var skin = CreateSkin(5f);

            var amount = _service.Sell(skin);

            Assert.AreEqual(default(Money), amount);
            Assert.AreEqual(default(Money), _wallet.Current);
        }

        [Test]
        public void Sell_SameSkinTwice_SecondReturnsZero()
        {
            var skin = AddSkin(5f);

            _service.Sell(skin);
            var secondAmount = _service.Sell(skin);

            Assert.AreEqual(default(Money), secondAmount);
            Assert.AreEqual(new Money(500), _wallet.Current);
        }

        [Test]
        public void Sell_ZeroPrice_RemovesSkinWithoutWalletChange()
        {
            var skin = AddSkin(0.001f);
            var changesCount = 0;
            _wallet.Changed += (sender, delta, current) => changesCount++;

            var amount = _service.Sell(skin);

            Assert.AreEqual(default(Money), amount);
            Assert.AreEqual(0, changesCount);
            Assert.IsTrue(_inventory.TryGet(skin.Id, out _) == false);
        }

        [Test]
        public void SellAll_SkinsInInventory_RemovesAllAndAddsRoundedSumOnce()
        {
            var skins = new List<Skin>()
            {
                AddSkin(1.004f),
                AddSkin(2.006f),
                AddSkin(0.114f),
            };
            var deltas = new List<Money>();
            _wallet.Changed += (sender, delta, current) => deltas.Add(delta);

            var amount = _service.SellAll(skins);

            Assert.AreEqual(new Money(312), amount);
            Assert.AreEqual(1, deltas.Count);
            Assert.AreEqual(new Money(312), deltas[0]);

            foreach (var skin in skins)
            {
                Assert.IsTrue(_inventory.TryGet(skin.Id, out _) == false);
            }
        }

        [Test]
        public void SellAll_SomeSkinsMissing_SellsOnlySkinsInInventory()
        {
            var soldBefore = AddSkin(4f);
            var kept = AddSkin(3f);
            var missing = CreateSkin(10f);
            _service.Sell(soldBefore);

            var amount = _service.SellAll(new List<Skin>() { soldBefore, kept, missing });

            Assert.AreEqual(new Money(300), amount);
            Assert.AreEqual(new Money(700), _wallet.Current);
        }

        [Test]
        public void SellAll_DuplicateSkin_SellsItOnce()
        {
            var skin = AddSkin(2f);

            var amount = _service.SellAll(new List<Skin>() { skin, skin });

            Assert.AreEqual(new Money(200), amount);
            Assert.AreEqual(new Money(200), _wallet.Current);
        }

        [Test]
        public void SellAll_Empty_ReturnsZeroWithoutWalletChange()
        {
            var changesCount = 0;
            _wallet.Changed += (sender, delta, current) => changesCount++;

            var amount = _service.SellAll(new List<Skin>());

            Assert.AreEqual(default(Money), amount);
            Assert.AreEqual(0, changesCount);
        }

        [TestCase(0.125f)]
        [TestCase(1.375f)]
        [TestCase(0.115f)]
        [TestCase(576.665f)]
        public void GetSellPrice_Midpoint_DisplayedEqualsCredited(float price)
        {
            var skin = AddSkin(price);
            var displayed = NumberCounterFormatter.FormatMoney(_service.GetSellPrice(skin).ToUnits());

            var amount = _service.Sell(skin);

            Assert.AreEqual(displayed, NumberCounterFormatter.FormatMoney(amount.ToUnits()));
            Assert.AreEqual(displayed, NumberCounterFormatter.FormatMoney(_wallet.Current.ToUnits()));
        }

        [Test]
        public void GetSellPrice_TwentySkins_EqualsSellAllCreditAndSumOfDisplayedPrices()
        {
            var skins = new List<Skin>();
            var displayedSumInCents = 0;

            for (var index = 0; index < 20; index++)
            {
                var skin = AddSkin(0.105f + index * 0.0371f);
                skins.Add(skin);
                displayedSumInCents += ParseDisplayedCents(NumberCounterFormatter.FormatMoney(_service.GetSellPrice(skin).ToUnits()));
            }

            var displayedTotal = _service.GetSellPrice(skins);

            var amount = _service.SellAll(skins);

            Assert.AreEqual(NumberCounterFormatter.FormatMoney(displayedTotal.ToUnits()), NumberCounterFormatter.FormatMoney(amount.ToUnits()));
            Assert.AreEqual(displayedSumInCents, amount.Cents);
            Assert.AreEqual(displayedTotal, _wallet.Current);
        }

        [Test]
        public void CanSell_InInventoryAndAfterSale_ReturnsTrueThenFalse()
        {
            var skin = AddSkin(1f);

            var before = _service.CanSell(skin);
            _service.Sell(skin);
            var after = _service.CanSell(skin);

            Assert.IsTrue(before == true);
            Assert.IsTrue(after == false);
        }

        [Test]
        public void SellAll_ThousandSkins_RaisesChangedOnce()
        {
            var skins = new List<Skin>();

            for (var index = 0; index < 1000; index++)
            {
                skins.Add(CreateSkin(1f));
            }

            _inventory.AddRange(skins);
            var changes = new List<InventoryChange>();
            _inventory.Changed += changes.Add;

            var amount = _service.SellAll(skins);

            Assert.AreEqual(1, changes.Count);
            Assert.AreEqual(1000, changes[0].Removed.Count);
            Assert.AreEqual(MoneyMath.FromUnits(1000f), amount);
            Assert.AreEqual(0, _inventory.Count);
        }

        [Test]
        public void CanSell_LockedSkin_ReturnsFalse()
        {
            var skin = AddSkin(1f);
            _skinLockService.Lock(skin.Id);

            var canSell = _service.CanSell(skin);

            Assert.IsTrue(canSell == false);
        }

        [Test]
        public void Sell_LockedSkin_ReturnsZeroAndKeepsSkinAndBalance()
        {
            var skin = AddSkin(5f);
            _skinLockService.Lock(skin.Id);

            var amount = _service.Sell(skin);

            Assert.AreEqual(default(Money), amount);
            Assert.AreEqual(default(Money), _wallet.Current);
            Assert.IsTrue(_inventory.TryGet(skin.Id, out _) == true);
        }

        [Test]
        public void SellAll_MixedLockedAndFree_SellsOnlyFreeAndPaysTheirSum()
        {
            var locked = AddSkin(10f);
            var firstFree = AddSkin(2f);
            var secondFree = AddSkin(3f);
            _skinLockService.Lock(locked.Id);

            var amount = _service.SellAll(new List<Skin>() { locked, firstFree, secondFree });

            Assert.AreEqual(new Money(500), amount);
            Assert.AreEqual(new Money(500), _wallet.Current);
            Assert.IsTrue(_inventory.TryGet(locked.Id, out _) == true);
            Assert.IsTrue(_inventory.TryGet(firstFree.Id, out _) == false);
            Assert.IsTrue(_inventory.TryGet(secondFree.Id, out _) == false);
        }
    }
}
