using System.Collections.Generic;
using Features.Skins.Configs;
using Features.Skins.Data;
using Features.Skins.Services;
using NUnit.Framework;
using Shared.Economy;
using Shared.Identifiers;
using Shared.Tests.EditMode;
using UnityEditor;
using UnityEngine;

namespace Features.Skins.Tests.EditMode
{
    public class SkinsDatabaseServiceTests
    {
        private const string CollectionA = "Collection_A";

        private List<SkinConfig> _configs;

        [SetUp]
        public void SetUp()
        {
            _configs = new List<SkinConfig>();
        }

        private SkinConfig AddConfig(float minPrice, float maxPrice, Rarity rarity = Rarity.MilSpec, string collection = null)
        {
            var config = ScriptableObject.CreateInstance<SkinConfig>();
            config.Id = EntityIds.CreateUnique<SkinId>("TestSkin");
            config.Price = new PriceRange(minPrice, maxPrice);
            config.Rarity = rarity;

            if (collection != null)
            {
                config.Collection = new SkinCollectionId(collection);
            }

            _configs.Add(config);

            return config;
        }

        private SkinsDatabaseService CreateService()
        {
            var allSkinsConfig = ScriptableObject.CreateInstance<AllSkinsConfig>();
            var serializedObject = new SerializedObject(allSkinsConfig);
            var skins = serializedObject.FindProperty("_skins");
            skins.arraySize = _configs.Count;

            for (var index = 0; index < _configs.Count; index++)
            {
                skins.GetArrayElementAtIndex(index).objectReferenceValue = _configs[index];
            }

            serializedObject.ApplyModifiedPropertiesWithoutUndo();

            var service = new SkinsDatabaseService(allSkinsConfig, new SkinsGlobalSettingsConfigBuilder().Build(), new FakeRandomSource());
            service.Init();

            return service;
        }

        [Test]
        public void GetByPriceOverlap_RangeInsideSkinRange_ReturnsSkin()
        {
            var wide = AddConfig(5f, 50f);
            AddConfig(100f, 200f);
            var service = CreateService();

            var result = service.GetByPriceOverlap(MoneyMath.FromUnits(10f), MoneyMath.FromUnits(20f));

            Assert.AreEqual(1, result.Count);
            Assert.AreSame(wide, result[0]);
        }

        [Test]
        public void GetByPriceOverlap_NoOverlap_ReturnsEmpty()
        {
            AddConfig(5f, 8f);
            AddConfig(100f, 200f);
            var service = CreateService();

            var result = service.GetByPriceOverlap(MoneyMath.FromUnits(10f), MoneyMath.FromUnits(20f));

            Assert.AreEqual(0, result.Count);
        }

        [Test]
        public void GetByPriceOverlap_TouchingBounds_ReturnsSkins()
        {
            var below = AddConfig(5f, 10f);
            var above = AddConfig(20f, 30f);
            var service = CreateService();

            var result = service.GetByPriceOverlap(MoneyMath.FromUnits(10f), MoneyMath.FromUnits(20f));

            CollectionAssert.AreEquivalent(new[] { below, above }, result);
        }

        [Test]
        public void GetByPriceOverlap_NarrowSkinAmongWideOnes_ReturnsOnlyOverlapping()
        {
            var wide = AddConfig(1f, 500f);
            AddConfig(2f, 3f);
            var inside = AddConfig(12f, 14f);
            AddConfig(300f, 400f);
            var service = CreateService();

            var result = service.GetByPriceOverlap(MoneyMath.FromUnits(10f), MoneyMath.FromUnits(20f));

            CollectionAssert.AreEquivalent(new[] { wide, inside }, result);
        }

        [Test]
        public void GetByCollectionAndRarity_KnownPair_ReturnsMatchingConfigs()
        {
            var first = AddConfig(1f, 2f, Rarity.Restricted, CollectionA);
            var second = AddConfig(1f, 2f, Rarity.Restricted, CollectionA);
            AddConfig(1f, 2f, Rarity.MilSpec, CollectionA);
            var service = CreateService();

            var result = service.GetByCollectionAndRarity(new SkinCollectionId(CollectionA), Rarity.Restricted);

            CollectionAssert.AreEquivalent(new[] { first, second }, result);
        }

        [Test]
        public void GetByCollectionAndRarity_UnknownCollection_ReturnsEmpty()
        {
            AddConfig(1f, 2f, Rarity.Restricted, CollectionA);
            var service = CreateService();

            var result = service.GetByCollectionAndRarity(new SkinCollectionId("Collection_Unknown"), Rarity.Restricted);

            Assert.AreEqual(0, result.Count);
        }
    }
}
