using System.Collections.Generic;
using Features.Cases.Configs;
using Features.Cases.Data;
using Features.OthersDrop.Configs;
using Features.OthersDrop.Services;
using Features.Skins.Configs;
using Features.Skins.Data;
using NUnit.Framework;
using QCore.Tools.Collections;
using Shared.Economy;
using Shared.Identifiers;
using Shared.Tests.EditMode;
using UnityEditor;
using UnityEngine;

namespace Features.OthersDrop.Tests.EditMode
{
    public class OthersDropGeneratorTests
    {
        private const float MinDropPrice = 10f;
        private const float ExpensivePrice = 20f;
        private const float CheapPrice = 5f;
        private const int MaxGenerationAttempts = 3;

        private readonly List<Object> _createdObjects = new List<Object>();

        private FakeCasesDatabaseService _casesDatabase;
        private FakeSkinFactory _skinFactory;
        private FakeRandomSource _random;
        private OthersDropGenerator _generator;

        [SetUp]
        public void SetUp()
        {
            _casesDatabase = new FakeCasesDatabaseService();
            _skinFactory = new FakeSkinFactory();
            _random = new FakeRandomSource();

            var skinsGlobalSettings = ScriptableObject.CreateInstance<SkinsGlobalSettingsConfig>();
            _createdObjects.Add(skinsGlobalSettings);

            _generator = new OthersDropGenerator(_casesDatabase, _skinFactory, _random, CreateConfig(), skinsGlobalSettings);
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

        private OthersDropConfig CreateConfig()
        {
            var config = ScriptableObject.CreateInstance<OthersDropConfig>();
            _createdObjects.Add(config);

            var serializedConfig = new SerializedObject(config);
            serializedConfig.FindProperty("_minDropPrice").floatValue = MinDropPrice;
            serializedConfig.FindProperty("_maxGenerationAttempts").intValue = MaxGenerationAttempts;
            serializedConfig.ApplyModifiedPropertiesWithoutUndo();

            return config;
        }

        private SkinConfig CreateSkinConfig(float minPrice = ExpensivePrice, float maxPrice = ExpensivePrice)
        {
            var config = ScriptableObject.CreateInstance<SkinConfig>();
            _createdObjects.Add(config);
            config.Id = EntityIds.CreateUnique<SkinId>("TestSkin");
            config.Price = new PriceRange(minPrice, maxPrice);

            return config;
        }

        private CaseConfig CreateCase(float price, params KeyValuePair<SkinConfig, float>[] skins)
        {
            var config = ScriptableObject.CreateInstance<CaseConfig>();
            _createdObjects.Add(config);
            config.Id = EntityIds.CreateUnique<CaseId>("TestCase");
            config.Price = price;
            config.SkinsMapEntries = new WeightedMap<SkinConfig>();

            foreach (var skin in skins)
            {
                config.SkinsMapEntries.Add(skin.Key, skin.Value);
            }

            return config;
        }

        private KeyValuePair<SkinConfig, float> Weighted(SkinConfig config, float weight)
        {
            return new KeyValuePair<SkinConfig, float>(config, weight);
        }

        [Test]
        public void TryNext_RollWithinCheapCaseShare_PicksCheapCase()
        {
            var cheapCaseSkin = CreateSkinConfig();
            var expensiveCaseSkin = CreateSkinConfig();
            _casesDatabase.AddCategory(CreateCase(1f, Weighted(cheapCaseSkin, 1f)), CreateCase(3f, Weighted(expensiveCaseSkin, 1f)));
            _random.Enqueue(0.7f);

            _generator.TryNext(out var skin);

            Assert.AreEqual(cheapCaseSkin.Id, skin.ConfigId);
        }

        [Test]
        public void TryNext_RollAboveCheapCaseShare_PicksExpensiveCase()
        {
            var cheapCaseSkin = CreateSkinConfig();
            var expensiveCaseSkin = CreateSkinConfig();
            _casesDatabase.AddCategory(CreateCase(1f, Weighted(cheapCaseSkin, 1f)), CreateCase(3f, Weighted(expensiveCaseSkin, 1f)));
            _random.Enqueue(0.8f);

            _generator.TryNext(out var skin);

            Assert.AreEqual(expensiveCaseSkin.Id, skin.ConfigId);
        }

        [Test]
        public void TryNext_CaseSkinWeights_AreRespected()
        {
            var frequentSkin = CreateSkinConfig();
            var rareSkin = CreateSkinConfig();
            _casesDatabase.AddCategory(CreateCase(1f, Weighted(frequentSkin, 3f), Weighted(rareSkin, 1f)));
            _random.Enqueue(0f);
            _random.Enqueue(0.7f);
            _random.Enqueue(0f);
            _random.Enqueue(0.8f);

            _generator.TryNext(out var first);
            _generator.TryNext(out var second);

            Assert.AreEqual(frequentSkin.Id, first.ConfigId);
            Assert.AreEqual(rareSkin.Id, second.ConfigId);
        }

        [Test]
        public void TryNext_FreeCase_IsNeverChosen()
        {
            var freeSkin = CreateSkinConfig();
            var paidSkin = CreateSkinConfig();
            _casesDatabase.AddCategory(CreateCase(0f, Weighted(freeSkin, 1f)), CreateCase(2f, Weighted(paidSkin, 1f)));
            _random.DefaultValue = 0f;

            _generator.TryNext(out var skin);

            Assert.AreEqual(paidSkin.Id, skin.ConfigId);
        }

        [Test]
        public void TryNext_CalledTwice_BuildsCasesMapOnce()
        {
            _casesDatabase.AddCategory(CreateCase(1f, Weighted(CreateSkinConfig(), 1f)));

            _generator.TryNext(out _);
            _generator.TryNext(out _);

            Assert.AreEqual(1, _casesDatabase.AllCasesReadsCount);
        }

        [Test]
        public void TryNext_SkinThatCannotReachMinPrice_IsNeverChosen()
        {
            var cheapSkin = CreateSkinConfig(CheapPrice, CheapPrice);
            var expensiveSkin = CreateSkinConfig();
            _casesDatabase.AddCategory(CreateCase(1f, Weighted(cheapSkin, 100f), Weighted(expensiveSkin, 1f)));
            _random.DefaultValue = 0f;

            _generator.TryNext(out var skin);

            Assert.AreEqual(expensiveSkin.Id, skin.ConfigId);
        }

        [Test]
        public void TryNext_CaseWithoutExpensiveSkins_IsNeverChosen()
        {
            var cheapCaseSkin = CreateSkinConfig(CheapPrice, CheapPrice);
            var expensiveCaseSkin = CreateSkinConfig();
            _casesDatabase.AddCategory(CreateCase(1f, Weighted(cheapCaseSkin, 1f)), CreateCase(100f, Weighted(expensiveCaseSkin, 1f)));
            _random.DefaultValue = 0f;

            _generator.TryNext(out var skin);

            Assert.AreEqual(expensiveCaseSkin.Id, skin.ConfigId);
        }

        [Test]
        public void TryNext_ExpensiveCasesShareWeight_ScalesWithEligibleSkinsShare()
        {
            var mixedCaseCheapSkin = CreateSkinConfig(CheapPrice, CheapPrice);
            var mixedCaseExpensiveSkin = CreateSkinConfig();
            var fullCaseSkin = CreateSkinConfig();
            _casesDatabase.AddCategory(
                CreateCase(1f, Weighted(mixedCaseCheapSkin, 3f), Weighted(mixedCaseExpensiveSkin, 1f)),
                CreateCase(1f, Weighted(fullCaseSkin, 1f)));
            _random.Enqueue(0.3f);

            _generator.TryNext(out var skin);

            Assert.AreEqual(fullCaseSkin.Id, skin.ConfigId);
        }

        [Test]
        public void TryNext_RolledPriceNotAboveMin_RerollsUntilExpensive()
        {
            _casesDatabase.AddCategory(CreateCase(1f, Weighted(CreateSkinConfig(0f, ExpensivePrice), 1f)));
            _skinFactory.EnqueueFloat(0.5f);
            _skinFactory.EnqueueFloat(0.75f);

            var isCreated = _generator.TryNext(out var skin);

            Assert.IsTrue(isCreated);
            Assert.AreEqual(MoneyMath.FromUnits(15f), skin.Price);
        }

        [Test]
        public void TryNext_AllAttemptsBelowMin_ReturnsFalse()
        {
            _casesDatabase.AddCategory(CreateCase(1f, Weighted(CreateSkinConfig(0f, ExpensivePrice), 1f)));

            for (var i = 0; i < MaxGenerationAttempts; i++)
            {
                _skinFactory.EnqueueFloat(0f);
            }

            var isCreated = _generator.TryNext(out var skin);

            Assert.IsFalse(isCreated);
            Assert.IsNull(skin);
        }

        [Test]
        public void TryNext_NoExpensiveSkinsAnywhere_ReturnsFalse()
        {
            _casesDatabase.AddCategory(CreateCase(1f, Weighted(CreateSkinConfig(CheapPrice, CheapPrice), 1f)));

            var isCreated = _generator.TryNext(out var skin);

            Assert.IsFalse(isCreated);
            Assert.IsNull(skin);
        }
    }
}
