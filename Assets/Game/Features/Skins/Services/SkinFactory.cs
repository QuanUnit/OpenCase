using Features.Skins.Configs;
using Shared.Economy;
using Shared.Tools.Random;
using Shared.Identifiers;
using Features.Skins.Data;

namespace Features.Skins.Services
{
    public class SkinFactory : ISkinFactory
    {
        private readonly SkinsGlobalSettingsConfig _globalConfig;
        private readonly IRandomSource _random;

        public SkinFactory(SkinsGlobalSettingsConfig globalConfig, IRandomSource random)
        {
            _globalConfig = globalConfig;
            _random = random;
        }

        public Skin CreateRandom(SkinConfig config)
        {
            var isStatTrak = RollStatTrak(config);
            var isSouvenir = RollSouvenir(config);
            var floatValue = RollFloat();

            return CreateSkin(config, floatValue, isStatTrak, isSouvenir);
        }

        public Skin Create(SkinConfig config, float floatValue, bool isStatTrak, bool isSouvenir)
        {
            return CreateSkin(config, floatValue, isStatTrak, isSouvenir);
        }

        public Skin Restore(SkinConfig config, SkinInstanceId id, float floatValue, bool isStatTrak, bool isSouvenir)
        {
            var price = CalculatePrice(config, floatValue, isStatTrak, isSouvenir);

            return new Skin(config.Id, id, floatValue, price, isStatTrak, isSouvenir);
        }

        public float RollFloat()
        {
            var floatValue = _random.Range(0f, 1f);

            return _globalConfig.FloatValueCurve.Evaluate(floatValue);
        }

        public bool RollStatTrak(SkinConfig config)
        {
            if (config.AvailableStatTrak == false)
            {
                return false;
            }

            return _random.Roll(_globalConfig.StatTrakChance);
        }

        public bool RollSouvenir(SkinConfig config)
        {
            if (config.AvailableSouvenir == false)
            {
                return false;
            }

            return _random.Roll(_globalConfig.SouvenirChance);
        }

        public Money CalculatePrice(SkinConfig config, float floatValue, bool isStatTrak, bool isSouvenir)
        {
            var priceT = _globalConfig.PriceByFloatValueCurve.Evaluate(floatValue);
            var price = config.Price.GetInRange(priceT);

            if (isStatTrak == true)
            {
                price *= _globalConfig.PriceMultiplierByStatTrak;
            }

            if (isSouvenir == true)
            {
                price *= _globalConfig.PriceMultiplierBySouvenir;
            }

            return MoneyMath.FromUnits(price);
        }

        public SkinPriceBounds GetPriceBounds(SkinConfig config, bool isStatTrak, bool isSouvenir)
        {
            var min = config.Price.MinPrice;
            var max = config.Price.MaxPrice;

            if (isStatTrak == true)
            {
                min *= _globalConfig.PriceMultiplierByStatTrak;
                max *= _globalConfig.PriceMultiplierByStatTrak;
            }

            if (isSouvenir == true)
            {
                min *= _globalConfig.PriceMultiplierBySouvenir;
                max *= _globalConfig.PriceMultiplierBySouvenir;
            }

            return new SkinPriceBounds(MoneyMath.FromUnits(min), MoneyMath.FromUnits(max));
        }

        private Skin CreateSkin(SkinConfig config, float floatValue, bool isStatTrak, bool isSouvenir)
        {
            var price = CalculatePrice(config, floatValue, isStatTrak, isSouvenir);
            var id = new SkinInstanceId(EntityIds.CreateUniqueValue(SkinInstanceId.EntityName));

            return new Skin(config.Id, id, floatValue, price, isStatTrak, isSouvenir);
        }
    }
}