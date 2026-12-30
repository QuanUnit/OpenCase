using System.Collections.Generic;
using Features.Cases.Configs;
using Features.Cases.Data;
using Features.Cases.Services;
using Features.Inventory.Data;
using Features.Inventory.Services;
using Features.Skins.Configs;
using Features.Skins.Data;
using Features.Wallet.Services;
using NUnit.Framework;
using QCore.Tools.Collections;
using Shared.Economy;
using Shared.Economy.Stakes;
using Shared.Tests.EditMode;
using UnityEngine;

namespace Features.Cases.Tests.EditMode
{
    public class CaseOpeningServiceTests
    {
        private readonly List<Object> _createdObjects = new List<Object>();

        private SkinConfig _firstSkin;
        private SkinConfig _secondSkin;
        private CaseConfig _caseConfig;
        private SoftCurrencyWallet _wallet;
        private InventoryService _inventory;
        private FakeRandomSource _random;
        private FreeCaseOpeningsService _freeOpenings;
        private List<(StakeSource Source, Money Stake, int Count)> _stakes;
        private CaseOpeningService _service;

        [SetUp]
        public void SetUp()
        {
            _firstSkin = CreateSkinConfig("Skin_First");
            _secondSkin = CreateSkinConfig("Skin_Second");

            _caseConfig = ScriptableObject.CreateInstance<CaseConfig>();
            _createdObjects.Add(_caseConfig);
            _caseConfig.Id = new CaseId("Case_Test");
            _caseConfig.Price = 1.5f;
            _caseConfig.SkinsMapEntries = new WeightedMap<SkinConfig>();
            _caseConfig.SkinsMapEntries.Add(_firstSkin, 1f);
            _caseConfig.SkinsMapEntries.Add(_secondSkin, 1f);

            var casesDatabase = new FakeCasesDatabaseService();
            casesDatabase.Add(_caseConfig);

            _wallet = new SoftCurrencyWallet();
            _inventory = new InventoryService();
            _random = new FakeRandomSource();
            _freeOpenings = new FreeCaseOpeningsService(casesDatabase);
            _stakes = new List<(StakeSource Source, Money Stake, int Count)>();
            var stakeNotifier = new StakeNotifier();
            stakeNotifier.Made += (source, stake, count) => _stakes.Add((source, stake, count));
            _service = new CaseOpeningService(casesDatabase, new FakeSkinFactory(), _inventory, _wallet, _random, stakeNotifier, _freeOpenings);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var createdObject in _createdObjects)
            {
                Object.DestroyImmediate(createdObject);
            }

            _createdObjects.Clear();
        }

        [Test]
        public void GetTotalPrice_Five_ReturnsPriceTimesCount()
        {
            var price = _service.GetTotalPrice(_caseConfig.Id, 5);

            Assert.That(price, Is.EqualTo(new Money(750)));
        }

        [Test]
        public void TryOpen_ExactBalanceForFive_SpendsAllAndAddsFive()
        {
            _wallet.Add(new Money(750));

            var opened = _service.TryOpen(_caseConfig.Id, 5, out var skins);

            Assert.That(opened, Is.True);
            Assert.That(skins.Count, Is.EqualTo(5));
            Assert.That(_wallet.Current, Is.EqualTo(default(Money)));
            Assert.That(_inventory.Count, Is.EqualTo(5));
        }

        [Test]
        public void TryOpen_NotEnoughMoney_ReturnsFalseAndChangesNothing()
        {
            _wallet.Add(new Money(749));
            var changedCount = 0;
            _inventory.Changed += _ => changedCount++;

            var opened = _service.TryOpen(_caseConfig.Id, 5, out var skins);

            Assert.That(opened, Is.False);
            Assert.That(skins, Is.Null);
            Assert.That(_wallet.Current, Is.EqualTo(new Money(749)));
            Assert.That(_inventory.Count, Is.EqualTo(0));
            Assert.That(changedCount, Is.EqualTo(0));
            Assert.That(_random.RollsCount, Is.EqualTo(0));
        }

        [Test]
        public void TryOpen_Five_NotifiesFiveSeparateStakes()
        {
            _wallet.Add(new Money(750));

            _service.TryOpen(_caseConfig.Id, 5, out _);

            Assert.That(_stakes, Is.EqualTo(new[] { (StakeSource.Case, new Money(150), 5) }));
        }

        [Test]
        public void TryOpen_NotEnoughMoney_DoesNotNotify()
        {
            _service.TryOpen(_caseConfig.Id, 1, out _);

            Assert.That(_stakes, Is.Empty);
        }

        [Test]
        public void TryOpenFree_WithZeroBalance_AddsSkinsAndKeepsWallet()
        {
            _freeOpenings.Add(_caseConfig.Id, 3);

            var opened = _service.TryOpenFree(_caseConfig.Id, 2, out var skins);

            Assert.That(opened, Is.True);
            Assert.That(skins.Count, Is.EqualTo(2));
            Assert.That(_inventory.Count, Is.EqualTo(2));
            Assert.That(_wallet.Current, Is.EqualTo(default(Money)));
            Assert.That(_freeOpenings.GetCount(_caseConfig.Id), Is.EqualTo(1));
        }

        [Test]
        public void TryOpenFree_DoesNotNotifyStake()
        {
            _freeOpenings.Add(_caseConfig.Id, 1);

            _service.TryOpenFree(_caseConfig.Id, 1, out _);

            Assert.That(_stakes, Is.Empty);
        }

        [Test]
        public void TryOpenFree_NotEnoughOpenings_ReturnsFalseAndChangesNothing()
        {
            _freeOpenings.Add(_caseConfig.Id, 1);

            var opened = _service.TryOpenFree(_caseConfig.Id, 2, out var skins);

            Assert.That(opened, Is.False);
            Assert.That(skins, Is.Null);
            Assert.That(_inventory.Count, Is.EqualTo(0));
            Assert.That(_freeOpenings.GetCount(_caseConfig.Id), Is.EqualTo(1));
            Assert.That(_random.RollsCount, Is.EqualTo(0));
        }

        [Test]
        public void TryOpen_Five_RaisesInventoryChangedOnce()
        {
            _wallet.Add(new Money(750));
            var changedCount = 0;
            InventoryChange lastChange = default;
            _inventory.Changed += change =>
            {
                changedCount++;
                lastChange = change;
            };

            _service.TryOpen(_caseConfig.Id, 5, out _);

            Assert.That(changedCount, Is.EqualTo(1));
            Assert.That(lastChange.Added.Count, Is.EqualTo(5));
        }

        [Test]
        public void TryOpen_UsesCaseWeights()
        {
            _wallet.Add(new Money(300));
            _random.Enqueue(0.75f);
            _random.Enqueue(0.25f);

            _service.TryOpen(_caseConfig.Id, 2, out var skins);

            Assert.That(skins[0].ConfigId, Is.EqualTo(_secondSkin.Id));
            Assert.That(skins[1].ConfigId, Is.EqualTo(_firstSkin.Id));
        }

        private SkinConfig CreateSkinConfig(string id)
        {
            var config = ScriptableObject.CreateInstance<SkinConfig>();
            _createdObjects.Add(config);
            config.Id = new SkinId(id);

            return config;
        }
    }
}
