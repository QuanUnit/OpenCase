using Features.Skins.Configs;
using Features.Skins.Data;
using Features.Skins.Services;
using NUnit.Framework;
using Shared.Economy;
using Shared.Tests.EditMode;
using UnityEngine;

namespace Features.Skins.Tests.EditMode
{
    public class SkinFactoryTests
    {
        private SkinConfig CreateSkinConfig(bool availableStatTrak, bool availableSouvenir)
        {
            var config = ScriptableObject.CreateInstance<SkinConfig>();
            config.Price = new PriceRange(10f, 20f);
            config.AvailableStatTrak = availableStatTrak;
            config.AvailableSouvenir = availableSouvenir;

            return config;
        }

        [Test]
        public void GetPriceBounds_NoFinish_ReturnsConfigRange()
        {
            var globalConfig = new SkinsGlobalSettingsConfigBuilder().Build();
            var factory = new SkinFactory(globalConfig, new FakeRandomSource());
            var config = CreateSkinConfig(true, true);
            config.Price = new PriceRange(2f, 10f);

            var bounds = factory.GetPriceBounds(config, false, false);

            Assert.AreEqual(new Money(200), bounds.Min);
            Assert.AreEqual(new Money(1000), bounds.Max);
        }

        [Test]
        public void GetPriceBounds_StatTrak_MultipliesBothBounds()
        {
            var globalConfig = new SkinsGlobalSettingsConfigBuilder()
                .WithPriceMultiplierByStatTrak(2f)
                .Build();
            var factory = new SkinFactory(globalConfig, new FakeRandomSource());
            var config = CreateSkinConfig(true, true);
            config.Price = new PriceRange(2f, 10f);

            var bounds = factory.GetPriceBounds(config, true, false);

            Assert.AreEqual(new Money(400), bounds.Min);
            Assert.AreEqual(new Money(2000), bounds.Max);
        }

        [Test]
        public void CreateRandom_NoModifiers_PriceInsideRange()
        {
            var globalConfig = new SkinsGlobalSettingsConfigBuilder().Build();
            var factory = new SkinFactory(globalConfig, new FakeRandomSource());
            var config = CreateSkinConfig(true, true);

            for (var index = 0; index < 100; index++)
            {
                var skin = factory.CreateRandom(config);

                Assert.IsTrue(skin.Price >= new Money(1000));
                Assert.IsTrue(skin.Price <= new Money(2000));
                Assert.IsTrue(skin.IsStatTrak == false);
                Assert.IsTrue(skin.IsSouvenir == false);
            }
        }

        [Test]
        public void CreateRandom_StatTrakChanceOne_AppliesMultiplier()
        {
            var globalConfig = new SkinsGlobalSettingsConfigBuilder()
                .WithStatTrakChance(1f)
                .WithPriceMultiplierByStatTrak(2f)
                .WithFloatValueCurve(AnimationCurve.Constant(0f, 1f, 0f))
                .WithPriceByFloatValueCurve(AnimationCurve.Constant(0f, 1f, 0f))
                .Build();
            var factory = new SkinFactory(globalConfig, new FakeRandomSource());
            var config = CreateSkinConfig(true, false);

            var skin = factory.CreateRandom(config);

            Assert.IsTrue(skin.IsStatTrak == true);
            Assert.AreEqual(new Money(2000), skin.Price);
        }

        [Test]
        public void CreateRandom_StatTrakNotAvailable_IgnoresChance()
        {
            var globalConfig = new SkinsGlobalSettingsConfigBuilder()
                .WithStatTrakChance(1f)
                .WithPriceMultiplierByStatTrak(2f)
                .WithFloatValueCurve(AnimationCurve.Constant(0f, 1f, 0f))
                .WithPriceByFloatValueCurve(AnimationCurve.Constant(0f, 1f, 0f))
                .Build();
            var factory = new SkinFactory(globalConfig, new FakeRandomSource());
            var config = CreateSkinConfig(false, false);

            var skin = factory.CreateRandom(config);

            Assert.IsTrue(skin.IsStatTrak == false);
            Assert.AreEqual(new Money(1000), skin.Price);
        }

        [Test]
        public void CreateRandom_SouvenirChanceOne_AppliesMultiplier()
        {
            var globalConfig = new SkinsGlobalSettingsConfigBuilder()
                .WithSouvenirChance(1f)
                .WithPriceMultiplierBySouvenir(3f)
                .WithFloatValueCurve(AnimationCurve.Constant(0f, 1f, 0f))
                .WithPriceByFloatValueCurve(AnimationCurve.Constant(0f, 1f, 0f))
                .Build();
            var factory = new SkinFactory(globalConfig, new FakeRandomSource());
            var config = CreateSkinConfig(false, true);

            var skin = factory.CreateRandom(config);

            Assert.IsTrue(skin.IsSouvenir == true);
            Assert.AreEqual(new Money(3000), skin.Price);
        }

        [Test]
        public void CreateRandom_KeepsSourceIdAndCreatesNewId()
        {
            var globalConfig = new SkinsGlobalSettingsConfigBuilder().Build();
            var factory = new SkinFactory(globalConfig, new FakeRandomSource());
            var config = CreateSkinConfig(false, false);

            var first = factory.CreateRandom(config);
            var second = factory.CreateRandom(config);

            Assert.AreEqual(config.Id, first.ConfigId);
            Assert.AreEqual(config.Id, second.ConfigId);
            Assert.AreNotEqual(first.Id, second.Id);
        }

        [Test]
        public void Create_GivenFloat_KeepsFloatAndPricesByCurve()
        {
            var globalConfig = new SkinsGlobalSettingsConfigBuilder().Build();
            var factory = new SkinFactory(globalConfig, new FakeRandomSource());
            var config = CreateSkinConfig(false, false);

            var skin = factory.Create(config, 0.25f, false, false);

            Assert.AreEqual(0.25f, skin.FloatValue, 0.0001f);
            Assert.AreEqual(new Money(1250), skin.Price);
        }

        [Test]
        public void Create_StatTrak_AppliesMultiplier()
        {
            var globalConfig = new SkinsGlobalSettingsConfigBuilder()
                .WithPriceMultiplierByStatTrak(2f)
                .Build();
            var factory = new SkinFactory(globalConfig, new FakeRandomSource());
            var config = CreateSkinConfig(true, false);

            var skin = factory.Create(config, 0f, true, false);

            Assert.IsTrue(skin.IsStatTrak == true);
            Assert.AreEqual(new Money(2000), skin.Price);
        }

        [Test]
        public void Create_ReturnsNotSouvenir()
        {
            var globalConfig = new SkinsGlobalSettingsConfigBuilder().Build();
            var factory = new SkinFactory(globalConfig, new FakeRandomSource());
            var config = CreateSkinConfig(false, true);

            var skin = factory.Create(config, 0.5f, false, false);

            Assert.IsTrue(skin.IsSouvenir == false);
        }

        [Test]
        public void Restore_KeepsIdFloatAndFlags()
        {
            var globalConfig = new SkinsGlobalSettingsConfigBuilder().Build();
            var factory = new SkinFactory(globalConfig, new FakeRandomSource());
            var config = CreateSkinConfig(true, true);
            var id = new SkinInstanceId("SkinInstance_Test");

            var skin = factory.Restore(config, id, 0.3f, true, false);

            Assert.IsTrue(skin.Id == id);
            Assert.AreEqual(0.3f, skin.FloatValue, 0.0001f);
            Assert.IsTrue(skin.IsStatTrak == true);
            Assert.IsTrue(skin.IsSouvenir == false);
            Assert.IsTrue(skin.ConfigId == config.Id);
        }

        [Test]
        public void Restore_SameInputs_SamePriceAsCreate()
        {
            var globalConfig = new SkinsGlobalSettingsConfigBuilder().Build();
            var factory = new SkinFactory(globalConfig, new FakeRandomSource());
            var config = CreateSkinConfig(false, false);
            var id = new SkinInstanceId("SkinInstance_Test");

            var restored = factory.Restore(config, id, 0.5f, false, false);
            var created = factory.Create(config, 0.5f, false, false);

            Assert.AreEqual(created.Price, restored.Price);
        }

        [Test]
        public void CalculatePrice_StatTrak_AppliesMultiplier()
        {
            var globalConfig = new SkinsGlobalSettingsConfigBuilder()
                .WithPriceMultiplierByStatTrak(2f)
                .WithPriceByFloatValueCurve(AnimationCurve.Constant(0f, 1f, 0f))
                .Build();
            var factory = new SkinFactory(globalConfig, new FakeRandomSource());
            var config = CreateSkinConfig(true, false);

            var plain = factory.CalculatePrice(config, 0.5f, false, false);
            var statTrak = factory.CalculatePrice(config, 0.5f, true, false);

            Assert.AreEqual(new Money(1000), plain);
            Assert.AreEqual(new Money(2000), statTrak);
        }

        [Test]
        public void CalculatePrice_SameInputsAsCreate_MatchesCreatedSkinPrice()
        {
            var globalConfig = new SkinsGlobalSettingsConfigBuilder().Build();
            var factory = new SkinFactory(globalConfig, new FakeRandomSource());
            var config = CreateSkinConfig(false, false);

            var price = factory.CalculatePrice(config, 0.7f, false, false);
            var created = factory.Create(config, 0.7f, false, false);

            Assert.AreEqual(created.Price, price);
        }

        [Test]
        public void Create_SouvenirFlag_KeepsFlagAndAppliesMultiplier()
        {
            var globalConfig = new SkinsGlobalSettingsConfigBuilder()
                .WithPriceMultiplierBySouvenir(3f)
                .WithPriceByFloatValueCurve(AnimationCurve.Constant(0f, 1f, 0f))
                .Build();
            var factory = new SkinFactory(globalConfig, new FakeRandomSource());
            var config = CreateSkinConfig(false, true);

            var skin = factory.Create(config, 0.5f, false, true);

            Assert.IsTrue(skin.IsSouvenir == true);
            Assert.AreEqual(new Money(3000), skin.Price);
        }
    }
}
