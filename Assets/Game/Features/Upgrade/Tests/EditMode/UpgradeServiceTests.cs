using System.Collections.Generic;
using System.Linq;
using Features.Inventory.Data;
using Features.Inventory.Services;
using Features.Skins.Configs;
using Features.Skins.Data;
using Features.Upgrade.Configs;
using Features.Upgrade.Data;
using Features.Upgrade.Services;
using Features.Wallet.Services;
using NUnit.Framework;
using Shared.Economy;
using Shared.Economy.Stakes;
using Shared.Identifiers;
using Shared.Tests.EditMode;
using UnityEngine;

namespace Features.Upgrade.Tests.EditMode
{
    public class UpgradeServiceTests
    {
        private const float Tolerance = 0.0001f;

        private FakeSkinsDatabaseService _skinsDatabase;
        private FakeSkinFactory _skinFactory;
        private FakeRandomSource _random;
        private InventoryService _inventory;
        private SoftCurrencyWallet _wallet;
        private StakeNotifier _stakeNotifier;
        private List<(StakeSource Source, Money Stake, int Count)> _stakes;

        [SetUp]
        public void SetUp()
        {
            _skinsDatabase = new FakeSkinsDatabaseService();
            _skinFactory = new FakeSkinFactory();
            _random = new FakeRandomSource();
            _inventory = new InventoryService();
            _wallet = new SoftCurrencyWallet();
            _stakeNotifier = new StakeNotifier();
            _stakes = new List<(StakeSource Source, Money Stake, int Count)>();
            _stakeNotifier.Made += (source, stake, count) => _stakes.Add((source, stake, count));
        }

        private UpgradeService CreateService(UpgradeConfig config)
        {
            return new UpgradeService(config, _skinsDatabase, _skinFactory, _inventory, _random, _wallet, _stakeNotifier);
        }

        private UpgradeService CreateService()
        {
            return CreateService(new UpgradeConfigBuilder().Build());
        }

        private Money Units(float units)
        {
            return MoneyMath.FromUnits(units);
        }

        private SkinConfig AddSkinConfig(float minPrice, float maxPrice, params float[] factoryPrices)
        {
            var config = ScriptableObject.CreateInstance<SkinConfig>();
            config.Id = EntityIds.CreateUnique<SkinId>("TestSkin");
            config.Price = new PriceRange(minPrice, maxPrice);

            _skinsDatabase.Add(config);
            _skinFactory.SetPrices(config, factoryPrices);

            return config;
        }

        private Skin AddSourceSkin(float price)
        {
            var skin = new Skin(EntityIds.CreateUnique<SkinId>("TestSkin"), EntityIds.CreateUnique<SkinInstanceId>(SkinInstanceId.EntityName), 0.1f, Units(price), false, false);
            _inventory.Add(skin);

            return skin;
        }

        private Skin CreateSkin(float price)
        {
            return new Skin(EntityIds.CreateUnique<SkinId>("TestSkin"), EntityIds.CreateUnique<SkinInstanceId>(SkinInstanceId.EntityName), 0.1f, Units(price), false, false);
        }

        [Test]
        public void CreateTargets_SeveralConfigsInWindow_ReturnsDistinctSortedTargetsAboveSource()
        {
            AddSkinConfig(15f, 25f, 19f);
            AddSkinConfig(15f, 25f, 21f);
            AddSkinConfig(15f, 25f, 20f);
            AddSkinConfig(30f, 40f, 35f);
            var source = AddSourceSkin(10f);
            var service = CreateService();

            var targets = service.CreateTargets(new[] { source }, 2f);

            Assert.AreEqual(3, targets.Count);
            Assert.AreEqual(Units(19f), targets[0].Price);
            Assert.AreEqual(Units(20f), targets[1].Price);
            Assert.AreEqual(Units(21f), targets[2].Price);
            Assert.AreEqual(3, targets.Select(target => target.ConfigId).Distinct().Count());
        }

        [Test]
        public void CreateTargets_MoreCandidatesThanTargetsCount_ReturnsTargetsCount()
        {
            for (var index = 0; index < 5; index++)
            {
                AddSkinConfig(15f, 25f, 20f);
            }

            var source = AddSourceSkin(10f);
            var service = CreateService(new UpgradeConfigBuilder().WithTargetsCount(2).Build());

            var targets = service.CreateTargets(new[] { source }, 2f);

            Assert.AreEqual(2, targets.Count);
        }

        [Test]
        public void CreateTargets_NoCandidates_ReturnsEmpty()
        {
            AddSkinConfig(1f, 5f, 3f);
            var source = AddSourceSkin(10f);
            var service = CreateService();

            var targets = service.CreateTargets(new[] { source }, 2f);

            Assert.AreEqual(0, targets.Count);
        }

        [Test]
        public void BuildTargets_EmptyPriceWindow_ReturnsEmptyList()
        {
            AddSkinConfig(100f, 200f, 150f);
            var source = AddSourceSkin(10f);
            var service = CreateService();

            var targets = service.CreateTargets(new[] { source }, 2f);

            Assert.IsNotNull(targets);
            Assert.AreEqual(0, targets.Count);
            Assert.AreEqual(0, _skinFactory.CalculatedCount);
        }

        [Test]
        public void BuildTargets_CreatesSkinsOnlyForReturnedTargets()
        {
            AddSkinConfig(15f, 25f, 19f, 30f, 21f);
            AddSkinConfig(15f, 25f, 30f);
            AddSkinConfig(15f, 25f, 20f);
            var source = AddSourceSkin(10f);
            var service = CreateService();

            var targets = service.CreateTargets(new[] { source }, 2f);

            Assert.AreEqual(2, targets.Count);
            Assert.AreEqual(targets.Count, _skinFactory.CreatedCount);
        }

        [Test]
        public void CreateTargets_SouvenirRolled_TargetIsSouvenirWithMultipliedPrice()
        {
            AddSkinConfig(15f, 25f, 10f);
            _skinFactory.IsSouvenirRolled = true;
            _skinFactory.SouvenirPriceMultiplier = 2f;
            var source = AddSourceSkin(10f);
            var service = CreateService();

            var targets = service.CreateTargets(new[] { source }, 2f);

            Assert.AreEqual(1, targets.Count);
            Assert.IsTrue(targets[0].IsSouvenir == true);
            Assert.AreEqual(Units(20f), targets[0].Price);
        }

        [Test]
        public void CreateTargets_ZeroPriceSource_ReturnsEmpty()
        {
            AddSkinConfig(0f, 1f, 0f);
            var source = AddSourceSkin(0f);
            var service = CreateService();

            var targets = service.CreateTargets(new[] { source }, 2f);

            Assert.AreEqual(0, targets.Count);
        }

        [Test]
        public void CreateTargets_TargetNotMoreExpensive_IsExcluded()
        {
            AddSkinConfig(9f, 11f, 10f);
            var source = AddSourceSkin(10f);
            var service = CreateService(new UpgradeConfigBuilder().WithPriceTolerance(0.1f).Build());

            var targets = service.CreateTargets(new[] { source }, 1.05f);

            Assert.AreEqual(0, targets.Count);
        }

        [Test]
        public void CreateTargets_ManyCandidates_TriesNoMoreThanMaxCandidates()
        {
            for (var index = 0; index < 10; index++)
            {
                AddSkinConfig(15f, 25f, 30f);
            }

            var source = AddSourceSkin(10f);
            var service = CreateService(new UpgradeConfigBuilder().WithMaxCandidates(3).WithTargetAttempts(2).Build());

            service.CreateTargets(new[] { source }, 2f);

            Assert.AreEqual(6, _skinFactory.CalculatedCount);
        }

        [Test]
        public void GetChance_WithExtra_AddsExtraToSourcePrice()
        {
            var source = AddSourceSkin(10f);
            var target = CreateSkin(40f);
            var service = CreateService(new UpgradeConfigBuilder().Build());

            var chance = service.GetChance(new[] { source }, target, Units(10f));

            Assert.AreEqual(0.5f, chance, Tolerance);
        }

        [TestCase(10f, 15f, 0.6666667f)]
        [TestCase(10f, 20f, 0.5f)]
        [TestCase(10f, 30f, 0.3333333f)]
        [TestCase(10f, 50f, 0.2f)]
        [TestCase(10f, 100f, 0.1f)]
        public void GetChance_FairMultipliers_EqualsPriceRatio(float sourcePrice, float targetPrice, float expected)
        {
            var source = AddSourceSkin(sourcePrice);
            var target = CreateSkin(targetPrice);
            var service = CreateService();

            var chance = service.GetChance(new[] { source }, target, default(Money));

            Assert.AreEqual(expected, chance, Tolerance);
        }

        [Test]
        public void GetChance_AboveMaxChance_ReturnsMaxChance()
        {
            var source = AddSourceSkin(10f);
            var target = CreateSkin(12f);
            var service = CreateService(new UpgradeConfigBuilder().WithMaxChance(0.8f).Build());

            var chance = service.GetChance(new[] { source }, target, Units(5f));

            Assert.AreEqual(0.8f, chance, Tolerance);
        }

        [Test]
        public void GetMaxExtra_EnoughMoney_ReturnsAmountToReachMaxChance()
        {
            var source = AddSourceSkin(10f);
            var target = CreateSkin(40f);
            var service = CreateService(new UpgradeConfigBuilder().WithMaxChance(0.8f).Build());
            _wallet.Add(Units(1000f));

            var maxExtra = service.GetMaxExtra(new[] { source }, target);

            Assert.AreEqual(Units(22f), maxExtra);
        }

        [Test]
        public void GetMaxExtra_LimitedByWallet_ReturnsBalance()
        {
            var source = AddSourceSkin(10f);
            var target = CreateSkin(40f);
            var service = CreateService();
            _wallet.Add(Units(5f));

            var maxExtra = service.GetMaxExtra(new[] { source }, target);

            Assert.AreEqual(Units(5f), maxExtra);
        }

        [Test]
        public void GetMaxExtra_EmptyWallet_ReturnsZero()
        {
            var source = AddSourceSkin(10f);
            var target = CreateSkin(40f);
            var service = CreateService();

            var maxExtra = service.GetMaxExtra(new[] { source }, target);

            Assert.AreEqual(default(Money), maxExtra);
        }

        [Test]
        public void GetMaxExtra_ChanceAlreadyCapped_ReturnsZero()
        {
            var source = AddSourceSkin(10f);
            var target = CreateSkin(11f);
            var service = CreateService();
            _wallet.Add(Units(1000f));

            var maxExtra = service.GetMaxExtra(new[] { source }, target);

            Assert.AreEqual(default(Money), maxExtra);
        }

        [Test]
        public void GetMaxExtra_RoundsDownToCents()
        {
            var source = AddSourceSkin(10f);
            var target = CreateSkin(40.01f);
            var service = CreateService(new UpgradeConfigBuilder().WithMaxChance(0.8f).Build());
            _wallet.Add(Units(1000f));

            var maxExtra = service.GetMaxExtra(new[] { source }, target);
            var uncappedChance = MoneyMath.Ratio(Units(10f) + maxExtra, Units(40.01f));

            Assert.AreEqual(Units(22f), maxExtra);
            Assert.IsTrue(uncappedChance <= 0.8f + 0.000001f);
        }

        [Test]
        public void GetMaxExtra_FractionalWalletBalance_ReturnsBalance()
        {
            var source = AddSourceSkin(10f);
            var target = CreateSkin(40f);
            var service = CreateService();
            _wallet.Add(Units(0.29f));

            var maxExtra = service.GetMaxExtra(new[] { source }, target);

            Assert.AreEqual(Units(0.29f), maxExtra);
        }

        [Test]
        public void Upgrade_MaxExtraOffer_IsNotRejectedAndSpendsExtra()
        {
            var source = AddSourceSkin(10f);
            var target = CreateSkin(400f);
            var service = CreateService();
            _wallet.Add(Units(5.299999f));
            var offer = service.CreateOffer(new[] { source }, target, service.GetMaxExtra(new[] { source }, target));
            var balanceBefore = _wallet.Current;
            _random.DefaultValue = 0f;

            var result = service.Upgrade(offer);

            Assert.AreNotEqual(UpgradeResult.Rejected, result);
            Assert.AreEqual(balanceBefore - offer.Extra, _wallet.Current);
        }

        [Test]
        public void CreateOffer_ExtraAboveMax_ClampsToMax()
        {
            var source = AddSourceSkin(10f);
            var target = CreateSkin(40f);
            var service = CreateService();
            _wallet.Add(Units(5f));

            var offer = service.CreateOffer(new[] { source }, target, Units(100f));

            Assert.AreEqual(Units(5f), offer.Extra);
            Assert.AreEqual(Units(10f), offer.SourcesPrice);
            Assert.AreEqual(service.GetChance(new[] { source }, target, Units(5f)), offer.Chance, Tolerance);
        }

        [Test]
        public void Upgrade_WithExtra_SpendsExactExtra()
        {
            var source = AddSourceSkin(10f);
            var target = CreateSkin(40f);
            var service = CreateService();
            _wallet.Add(Units(100f));
            var offer = service.CreateOffer(new[] { source }, target, Units(12.34f));
            _random.DefaultValue = 0f;

            var result = service.Upgrade(offer);

            Assert.AreEqual(UpgradeResult.Success, result);
            Assert.AreEqual(Units(87.66f), _wallet.Current);
            Assert.IsTrue(_inventory.TryGet(target.Id, out _) == true);
        }

        [Test]
        public void Upgrade_Lost_SpendsExtraAndRemovesSource()
        {
            var source = AddSourceSkin(10f);
            var target = CreateSkin(40f);
            var service = CreateService();
            _wallet.Add(Units(100f));
            var offer = service.CreateOffer(new[] { source }, target, Units(10f));
            _random.DefaultValue = 1f;

            var result = service.Upgrade(offer);

            Assert.AreEqual(UpgradeResult.Lost, result);
            Assert.AreEqual(Units(90f), _wallet.Current);
            Assert.IsTrue(_inventory.TryGet(source.Id, out _) == false);
            Assert.IsTrue(_inventory.TryGet(target.Id, out _) == false);
        }

        [TestCase(0f)]
        [TestCase(1f)]
        public void Upgrade_AnyOutcome_NotifiesSourcesPlusExtra(float roll)
        {
            var source = AddSourceSkin(10f);
            var target = CreateSkin(40f);
            var service = CreateService();
            _wallet.Add(Units(100f));
            var offer = service.CreateOffer(new[] { source }, target, Units(12.34f));
            _random.DefaultValue = roll;

            service.Upgrade(offer);

            Assert.That(_stakes, Is.EqualTo(new[] { (StakeSource.Upgrade, Units(22.34f), 1) }));
        }

        [Test]
        public void Upgrade_Rejected_DoesNotNotify()
        {
            var source = AddSourceSkin(10f);
            var service = CreateService();
            var offer = service.CreateOffer(new[] { source }, CreateSkin(40f), default(Money));
            _inventory.Remove(source);

            service.Upgrade(offer);

            Assert.That(_stakes, Is.Empty);
        }

        [Test]
        public void Upgrade_ZeroExtra_DoesNotTouchWallet()
        {
            var source = AddSourceSkin(10f);
            var target = CreateSkin(40f);
            var service = CreateService();
            var offer = service.CreateOffer(new[] { source }, target, default(Money));
            _random.DefaultValue = 0f;

            var result = service.Upgrade(offer);

            Assert.AreEqual(UpgradeResult.Success, result);
            Assert.AreEqual(default(Money), _wallet.Current);
        }

        [Test]
        public void Upgrade_NotEnoughMoney_ReturnsRejectedWithoutChanges()
        {
            var source = AddSourceSkin(10f);
            var target = CreateSkin(40f);
            var service = CreateService();
            _wallet.Add(Units(10f));
            var offer = service.CreateOffer(new[] { source }, target, Units(10f));
            _wallet.Spend(Units(5f));

            var result = service.Upgrade(offer);

            Assert.AreEqual(UpgradeResult.Rejected, result);
            Assert.IsTrue(_inventory.TryGet(source.Id, out _) == true);
            Assert.AreEqual(Units(5f), _wallet.Current);
            Assert.AreEqual(0, _random.RollsCount);
        }

        [Test]
        public void Upgrade_SourceNotInInventory_ReturnsRejected()
        {
            var source = AddSourceSkin(10f);
            var target = CreateSkin(40f);
            var service = CreateService();
            var offer = service.CreateOffer(new[] { source }, target, default(Money));
            _inventory.Remove(source);
            _random.DefaultValue = 0f;

            var result = service.Upgrade(offer);

            Assert.AreEqual(UpgradeResult.Rejected, result);
            Assert.AreEqual(0, _random.RollsCount);
            Assert.IsTrue(_inventory.TryGet(target.Id, out _) == false);
        }

        [Test]
        public void Upgrade_ValidOffer_PassesOfferChanceToRoller()
        {
            var source = AddSourceSkin(10f);
            var target = CreateSkin(20f);
            var service = CreateService();
            var offer = service.CreateOffer(new[] { source }, target, default(Money));

            service.Upgrade(offer);

            Assert.AreEqual(offer.Chance, _random.LastChance, Tolerance);
        }

        [Test]
        public void CreateTargets_SeveralSources_UsesSumOfPrices()
        {
            AddSkinConfig(15f, 25f, 20f);
            AddSkinConfig(30f, 50f, 40f);
            var sources = new[] { AddSourceSkin(4f), AddSourceSkin(6f) };
            var service = CreateService();

            var targets = service.CreateTargets(sources, 2f);

            Assert.AreEqual(1, targets.Count);
            Assert.AreEqual(Units(20f), targets[0].Price);
        }

        [Test]
        public void CreateTargets_NoSources_ReturnsEmpty()
        {
            AddSkinConfig(15f, 25f, 20f);
            var service = CreateService();

            var targets = service.CreateTargets(new Skin[0], 2f);

            Assert.AreEqual(0, targets.Count);
        }

        [Test]
        public void GetChance_SeveralSources_UsesSumOfPricesAndExtra()
        {
            var sources = new[] { AddSourceSkin(5f), AddSourceSkin(10f) };
            var target = CreateSkin(40f);
            var service = CreateService();

            var chance = service.GetChance(sources, target, Units(5f));

            Assert.AreEqual(0.5f, chance, Tolerance);
        }

        [Test]
        public void GetMaxExtra_SeveralSources_SubtractsSumOfPrices()
        {
            var sources = new[] { AddSourceSkin(4f), AddSourceSkin(6f) };
            var target = CreateSkin(40f);
            var service = CreateService(new UpgradeConfigBuilder().WithMaxChance(0.8f).Build());
            _wallet.Add(Units(1000f));

            var maxExtra = service.GetMaxExtra(sources, target);

            Assert.AreEqual(Units(22f), maxExtra);
        }

        [Test]
        public void Upgrade_SeveralSourcesSuccess_RemovesAllSourcesAndAddsTarget()
        {
            var first = AddSourceSkin(5f);
            var second = AddSourceSkin(5f);
            var target = CreateSkin(20f);
            var service = CreateService();
            var offer = service.CreateOffer(new[] { first, second }, target, default(Money));
            _random.DefaultValue = 0f;

            var result = service.Upgrade(offer);

            Assert.AreEqual(UpgradeResult.Success, result);
            Assert.IsTrue(_inventory.TryGet(first.Id, out _) == false);
            Assert.IsTrue(_inventory.TryGet(second.Id, out _) == false);
            Assert.IsTrue(_inventory.TryGet(target.Id, out _) == true);
        }

        [Test]
        public void Upgrade_Success_RaisesChangedOnce()
        {
            var first = AddSourceSkin(5f);
            var second = AddSourceSkin(5f);
            var target = CreateSkin(20f);
            var service = CreateService();
            var offer = service.CreateOffer(new[] { first, second }, target, default(Money));
            var changes = new List<InventoryChange>();
            _inventory.Changed += changes.Add;
            _random.DefaultValue = 0f;

            service.Upgrade(offer);

            Assert.AreEqual(1, changes.Count);
            Assert.AreEqual(2, changes[0].Removed.Count);
            Assert.AreEqual(1, changes[0].Added.Count);
            Assert.AreSame(target, changes[0].Added[0]);
        }

        [Test]
        public void Upgrade_Lost_RaisesChangedOnce()
        {
            var source = AddSourceSkin(5f);
            var target = CreateSkin(20f);
            var service = CreateService();
            var offer = service.CreateOffer(new[] { source }, target, default(Money));
            var changes = new List<InventoryChange>();
            _inventory.Changed += changes.Add;
            _random.DefaultValue = 1f;

            service.Upgrade(offer);

            Assert.AreEqual(1, changes.Count);
            Assert.AreEqual(1, changes[0].Removed.Count);
            Assert.AreEqual(0, changes[0].Added.Count);
        }

        [Test]
        public void Upgrade_SeveralSourcesLost_RemovesAllSources()
        {
            var first = AddSourceSkin(5f);
            var second = AddSourceSkin(5f);
            var target = CreateSkin(20f);
            var service = CreateService();
            var offer = service.CreateOffer(new[] { first, second }, target, default(Money));
            _random.DefaultValue = 1f;

            var result = service.Upgrade(offer);

            Assert.AreEqual(UpgradeResult.Lost, result);
            Assert.IsTrue(_inventory.TryGet(first.Id, out _) == false);
            Assert.IsTrue(_inventory.TryGet(second.Id, out _) == false);
            Assert.IsTrue(_inventory.TryGet(target.Id, out _) == false);
        }

        [Test]
        public void Upgrade_OneOfSourcesNotInInventory_ReturnsRejectedWithoutChanges()
        {
            var first = AddSourceSkin(5f);
            var second = AddSourceSkin(5f);
            var target = CreateSkin(20f);
            var service = CreateService();
            _wallet.Add(Units(10f));
            var offer = service.CreateOffer(new[] { first, second }, target, Units(2f));
            _inventory.Remove(second);

            var result = service.Upgrade(offer);

            Assert.AreEqual(UpgradeResult.Rejected, result);
            Assert.IsTrue(_inventory.TryGet(first.Id, out _) == true);
            Assert.AreEqual(Units(10f), _wallet.Current);
            Assert.AreEqual(0, _random.RollsCount);
        }

        [Test]
        public void CreateOffer_SourcesListChangedAfterwards_OfferKeepsOriginalSources()
        {
            var first = AddSourceSkin(5f);
            var second = AddSourceSkin(5f);
            var sources = new List<Skin>() { first, second };
            var service = CreateService();

            var offer = service.CreateOffer(sources, CreateSkin(20f), default(Money));
            sources.Clear();

            Assert.AreEqual(2, offer.Sources.Count);
        }
    }
}
