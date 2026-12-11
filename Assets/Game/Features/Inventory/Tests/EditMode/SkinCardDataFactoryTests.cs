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
        public void CreateIconSource_Config_UsesConfigSpriteSourceAndLoader()
        {
            var source = _factory.CreateIconSource(_config);

            Assert.AreSame(_contentLoader, source.Loader);
            Assert.AreSame(_config.ContextData.SpriteSource, source.Reference);
            Assert.IsFalse(source.IsEmpty);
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

        [Test]
        public void Create_Skin_FillsWearShortNameAndFloat()
        {
            _database.SetWear(Wear.FactoryNew);
            var skin = new Skin(_config.Id, EntityIds.CreateUnique<SkinInstanceId>(SkinInstanceId.EntityName), 0.03f, new Money(9999), false, false);

            var data = _factory.Create(skin);

            Assert.AreEqual("FN", data.WearShortName);
            Assert.AreEqual("FactoryNew", data.WearName);
            Assert.IsTrue(data.HasFloat);
            Assert.AreEqual(0.03f, data.FloatValue);
        }

        [Test]
        public void Create_Skin_UsesSellPriceFromSellService()
        {
            var data = _factory.Create(CreateSkin(false, false));

            Assert.IsTrue(data.HasPrice);
            Assert.AreEqual(new Money(1234), data.Price);
        }

        [Test]
        public void Create_Skin_CopiesStatTrakAndSouvenir()
        {
            var statTrak = _factory.Create(CreateSkin(true, false));
            var souvenir = _factory.Create(CreateSkin(false, true));

            Assert.IsTrue(statTrak.IsStatTrak);
            Assert.AreEqual(SkinFinish.StatTrak, statTrak.Finish);
            Assert.IsTrue(souvenir.IsSouvenir);
            Assert.AreEqual(SkinFinish.Souvenir, souvenir.Finish);
        }

        [Test]
        public void Create_Skin_LoudnessFromRarity()
        {
            _config.Rarity = Rarity.Covert;
            Assert.AreEqual(SkinCardLoudness.Loud, _factory.Create(CreateSkin(false, false)).Loudness);

            _config.Rarity = Rarity.MilSpec;
            Assert.AreEqual(SkinCardLoudness.Quiet, _factory.Create(CreateSkin(false, false)).Loudness);

            _config.Rarity = Rarity.Classified;
            Assert.AreEqual(SkinCardLoudness.Medium, _factory.Create(CreateSkin(false, false)).Loudness);
        }

        [Test]
        public void Create_Config_HasNoPriceNoFloatNoFinish()
        {
            var data = _factory.Create(_config);

            Assert.IsFalse(data.HasPrice);
            Assert.IsFalse(data.HasFloat);
            Assert.AreEqual(string.Empty, data.WearShortName);
            Assert.AreEqual(SkinFinish.None, data.Finish);
            Assert.AreSame(_config, data.Config);
        }

        [Test]
        public void Create_ConfigWithPrice_HasPrice()
        {
            var data = _factory.Create(_config, new Money(555));

            Assert.IsTrue(data.HasPrice);
            Assert.AreEqual(new Money(555), data.Price);
            Assert.IsFalse(data.HasFloat);
        }

        private class FakeSkinsDatabaseService : ISkinsDatabaseService
        {
            private readonly SkinConfig _config;
            private Wear _wear;

            public FakeSkinsDatabaseService(SkinConfig config, Wear wear)
            {
                _config = config;
                _wear = wear;
            }

            public void SetWear(Wear wear)
            {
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

            public string GetWearShortName(Wear wear)
            {
                return wear == Wear.FactoryNew ? "FN" : "FT";
            }

            public SkinCardLoudness GetLoudness(Rarity rarity)
            {
                switch (rarity)
                {
                    case Rarity.Covert:
                        return SkinCardLoudness.Loud;
                    case Rarity.Classified:
                        return SkinCardLoudness.Medium;
                    default:
                        return SkinCardLoudness.Quiet;
                }
            }

            public string GetRarityTitle(Rarity rarity)
            {
                return rarity.ToString();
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

        [Test]
        public void Create_SkinWithPrice_KeepsInstanceFlagsAndUsesGivenPrice()
        {
            var skin = CreateSkin(true, true);

            var data = _factory.Create(skin, new Money(777));

            Assert.AreEqual(new Money(777), data.Price);
            Assert.IsTrue(data.HasPrice);
            Assert.IsTrue(data.IsStatTrak);
            Assert.IsTrue(data.IsSouvenir);
            Assert.AreEqual("FT", data.WearShortName);
        }
    }
}
