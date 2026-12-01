using System;
using System.Collections.Generic;
using Features.Inventory.Services;
using Features.Skins.Configs;
using Features.Skins.Data;
using Features.Skins.Services;
using NUnit.Framework;
using Shared.ContentLoading;
using Shared.Economy;
using Shared.Identifiers;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Object = UnityEngine.Object;

namespace Features.Inventory.Tests.EditMode
{
    public class SkinCardDataFactoryTests
    {
        private const string AtlasGuid = "0123456789abcdef0123456789abcdef";
        private const string SpriteName = "Redline";

        private static readonly Color MilSpecColor = new Color(0.1f, 0.2f, 0.9f, 1f);

        private SkinConfig _config;
        private FakeSkinsDatabaseService _database;
        private FakeSkinsUIContextDataService _uiContext;
        private FakeSkinSellService _sellService;
        private FakeContentLoader _contentLoader;
        private SkinCardDataFactory _factory;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<SkinConfig>();
            _config.Id = EntityIds.CreateUnique<SkinId>("TestSkin");
            _config.Name = "Redline";
            _config.Rarity = Rarity.MilSpec;
            _config.ContextData.SpriteSource = new AssetReferenceAtlasedSprite(AtlasGuid) { SubObjectName = SpriteName };

            _database = new FakeSkinsDatabaseService(_config, Wear.FieldTested);
            _uiContext = new FakeSkinsUIContextDataService(MilSpecColor);
            _sellService = new FakeSkinSellService(new Money(1234));
            _contentLoader = new FakeContentLoader();
            _factory = new SkinCardDataFactory(_database, _uiContext, _sellService, _contentLoader);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_config);
        }

        private Skin CreateSkin(bool isStatTrak, bool isSouvenir)
        {
            return new Skin(_config.Id, EntityIds.CreateUnique<SkinInstanceId>(SkinInstanceId.EntityName), 0.2f, new Money(9999), isStatTrak, isSouvenir);
        }

        [Test]
        public void CreatePresentation_Skin_UsesSellPriceFromSellService()
        {
            var skin = CreateSkin(true, false);

            var presentation = _factory.CreatePresentation(skin);

            Assert.AreEqual(new Money(1234), presentation.SellPrice);
            Assert.AreEqual("Redline", presentation.Name);
            Assert.AreEqual("FieldTested", presentation.WearName);
            Assert.AreEqual(MilSpecColor, presentation.RarityColor);
            Assert.IsTrue(presentation.IsStatTrak);
            Assert.IsFalse(presentation.IsSouvenir);
            Assert.AreSame(_config, presentation.Config);
        }

        [Test]
        public void CreatePresentation_Config_UsesRarityVisual()
        {
            var presentation = _factory.CreatePresentation(_config);

            Assert.AreEqual(MilSpecColor, presentation.RarityColor);
            Assert.AreEqual(MilSpecColor, presentation.RarityVisual.RarityMainColor);
            Assert.AreEqual(string.Empty, presentation.WearName);
            Assert.AreEqual(default(Money), presentation.SellPrice);
            Assert.IsFalse(presentation.IsStatTrak);
            Assert.IsFalse(presentation.IsSouvenir);
        }

        [Test]
        public void CreateIconSource_Config_UsesConfigSpriteSourceAndLoader()
        {
            var source = _factory.CreateIconSource(_config);

            Assert.AreSame(_contentLoader, source.Loader);
            Assert.AreSame(_config.ContextData.SpriteSource, source.Reference);
            Assert.IsFalse(source.IsEmpty);
        }

        [Test]
        public void CreateCardData_Skin_UsesIconSourceOfConfig()
        {
            var skin = CreateSkin(false, true);

            var data = _factory.CreateCardData(skin);

            Assert.AreSame(_contentLoader, data.Icon.Loader);
            Assert.AreSame(_config.ContextData.SpriteSource, data.Icon.Reference);
            Assert.AreEqual("Redline", data.Name);
            Assert.AreEqual(new Money(1234).ToUnits(), data.Price);
            Assert.IsTrue(data.IsSouvenir);
        }

        [Test]
        public void CreateEntry_Skin_UsesRarityAndSellPrice()
        {
            var skin = CreateSkin(false, false);

            var entry = _factory.CreateEntry(skin);

            Assert.AreEqual(Rarity.MilSpec, entry.Rarity);
            Assert.AreEqual(new Money(1234), entry.Price);
            Assert.AreSame(skin, entry.Skin);
        }

        private class FakeSkinsDatabaseService : ISkinsDatabaseService
        {
            private readonly SkinConfig _config;
            private readonly Wear _wear;

            public FakeSkinsDatabaseService(SkinConfig config, Wear wear)
            {
                _config = config;
                _wear = wear;
            }

            public IEnumerable<SkinConfig> AllSkinsConfigs => new[] { _config };

            public SkinConfig GetSkinConfigById(SkinId id)
            {
                return _config;
            }

            public bool TryGetSkinConfig(SkinId id, out SkinConfig config)
            {
                config = _config;

                return true;
            }

            public Wear GetSkinWear(Skin skin)
            {
                return _wear;
            }

            public Rarity GetSkinRarity(Skin skin)
            {
                return _config.Rarity;
            }

            public IReadOnlyList<SkinConfig> GetByPriceOverlap(Money min, Money max)
            {
                return new[] { _config };
            }

            public IReadOnlyList<SkinConfig> GetByCollectionAndRarity(SkinCollectionId collection, Rarity rarity)
            {
                return new[] { _config };
            }
        }

        private class FakeSkinsUIContextDataService : ISkinsUIContextDataService
        {
            private readonly Color _color;

            public FakeSkinsUIContextDataService(Color color)
            {
                _color = color;
            }

            public RarityVisual GetRarityVisual(Rarity rarity)
            {
                return new RarityVisual() { RarityMainColor = _color };
            }

            public string GetWearName(Wear wear)
            {
                return wear.ToString();
            }
        }

        private class FakeContentLoader : IContentLoader
        {
            public int TrackedKeysCount => 0;

            public ContentHandle<T> Acquire<T>(AssetReference reference) where T : Object
            {
                throw new NotSupportedException();
            }
        }

        private class FakeSkinSellService : ISkinSellService
        {
            private readonly Money _price;

            public FakeSkinSellService(Money price)
            {
                _price = price;
            }

            public Money GetSellPrice(Skin skin)
            {
                return _price;
            }

            public Money GetSellPrice(IReadOnlyList<Skin> skins)
            {
                return _price;
            }

            public bool CanSell(Skin skin)
            {
                return true;
            }

            public Money Sell(Skin skin)
            {
                return _price;
            }

            public Money SellAll(IReadOnlyList<Skin> skins)
            {
                return _price;
            }
        }
    }
}
