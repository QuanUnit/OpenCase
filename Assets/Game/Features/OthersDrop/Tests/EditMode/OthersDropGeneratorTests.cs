using System.Collections.Generic;
using Features.Cases.Configs;
using Features.Cases.Data;
using Features.OthersDrop.Services;
using Features.Skins.Configs;
using Features.Skins.Data;
using NUnit.Framework;
using QCore.Tools.Collections;
using Shared.Identifiers;
using Shared.Tests.EditMode;
using UnityEngine;

namespace Features.OthersDrop.Tests.EditMode
{
    public class OthersDropGeneratorTests
    {
        private readonly List<Object> _createdObjects = new List<Object>();

        private FakeCasesDatabaseService _casesDatabase;
        private FakeRandomSource _random;
        private OthersDropGenerator _generator;

        [SetUp]
        public void SetUp()
        {
            _casesDatabase = new FakeCasesDatabaseService();
            _random = new FakeRandomSource();
            _generator = new OthersDropGenerator(_casesDatabase, new FakeSkinFactory(), _random);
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

        private SkinConfig CreateSkinConfig()
        {
            var config = ScriptableObject.CreateInstance<SkinConfig>();
            _createdObjects.Add(config);
            config.Id = EntityIds.CreateUnique<SkinId>("TestSkin");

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
        public void Next_RollWithinCheapCaseShare_PicksCheapCase()
        {
            var cheapSkin = CreateSkinConfig();
            var expensiveSkin = CreateSkinConfig();
            _casesDatabase.AddCategory(CreateCase(1f, Weighted(cheapSkin, 1f)), CreateCase(3f, Weighted(expensiveSkin, 1f)));
            _random.Enqueue(0.7f);

            var skin = _generator.Next();

            Assert.AreEqual(cheapSkin.Id, skin.ConfigId);
        }

        [Test]
        public void Next_RollAboveCheapCaseShare_PicksExpensiveCase()
        {
            var cheapSkin = CreateSkinConfig();
            var expensiveSkin = CreateSkinConfig();
            _casesDatabase.AddCategory(CreateCase(1f, Weighted(cheapSkin, 1f)), CreateCase(3f, Weighted(expensiveSkin, 1f)));
            _random.Enqueue(0.8f);

            var skin = _generator.Next();

            Assert.AreEqual(expensiveSkin.Id, skin.ConfigId);
        }

        [Test]
        public void Next_CaseSkinWeights_AreRespected()
        {
            var frequentSkin = CreateSkinConfig();
            var rareSkin = CreateSkinConfig();
            _casesDatabase.AddCategory(CreateCase(1f, Weighted(frequentSkin, 3f), Weighted(rareSkin, 1f)));
            _random.Enqueue(0f);
            _random.Enqueue(0.7f);
            _random.Enqueue(0f);
            _random.Enqueue(0.8f);

            var first = _generator.Next();
            var second = _generator.Next();

            Assert.AreEqual(frequentSkin.Id, first.ConfigId);
            Assert.AreEqual(rareSkin.Id, second.ConfigId);
        }

        [Test]
        public void Next_FreeCase_IsNeverChosen()
        {
            var freeSkin = CreateSkinConfig();
            var paidSkin = CreateSkinConfig();
            _casesDatabase.AddCategory(CreateCase(0f, Weighted(freeSkin, 1f)), CreateCase(2f, Weighted(paidSkin, 1f)));
            _random.DefaultValue = 0f;

            var skin = _generator.Next();

            Assert.AreEqual(paidSkin.Id, skin.ConfigId);
        }

        [Test]
        public void Next_CalledTwice_BuildsCasesMapOnce()
        {
            _casesDatabase.AddCategory(CreateCase(1f, Weighted(CreateSkinConfig(), 1f)));

            _generator.Next();
            _generator.Next();

            Assert.AreEqual(1, _casesDatabase.AllCasesReadsCount);
        }
    }
}
