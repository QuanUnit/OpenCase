using System.Collections.Generic;
using Features.Skins.Configs;
using Features.Skins.Data;
using Features.Skins.Services;
using Shared.Economy;
using Shared.Identifiers;

namespace Features.Upgrade.Tests.EditMode
{
    public class FakeSkinFactory : ISkinFactory
    {
        private const float FloatStep = 0.0001f;

        public int CreatedCount { get; private set; }
        public int CalculatedCount { get; private set; }
        public bool IsSouvenirRolled { get; set; }
        public float SouvenirPriceMultiplier { get; set; } = 1f;

        private readonly Dictionary<SkinConfig, Queue<float>> _prices = new Dictionary<SkinConfig, Queue<float>>();
        private readonly Dictionary<SkinConfig, float> _lastPrices = new Dictionary<SkinConfig, float>();
        private readonly Dictionary<float, Money> _pricesByFloat = new Dictionary<float, Money>();

        private int _floatCounter;

        public void SetPrices(SkinConfig config, params float[] prices)
        {
            _prices[config] = new Queue<float>(prices);
        }

        public Skin CreateRandom(SkinConfig config)
        {
            var floatValue = RollFloat();
            CalculatePrice(config, floatValue, false, false);

            return Create(config, floatValue, false, false);
        }

        public Skin Create(SkinConfig config, float floatValue, bool isStatTrak, bool isSouvenir)
        {
            CreatedCount++;

            _pricesByFloat.TryGetValue(floatValue, out var price);

            return new Skin(config.Id, EntityIds.CreateUnique<SkinInstanceId>(SkinInstanceId.EntityName), floatValue, price, isStatTrak, isSouvenir);
        }

        public Skin Restore(SkinConfig config, SkinInstanceId id, float floatValue, bool isStatTrak, bool isSouvenir)
        {
            return new Skin(config.Id, id, floatValue, default(Money), isStatTrak, isSouvenir);
        }

        public Money CalculatePrice(SkinConfig config, float floatValue, bool isStatTrak, bool isSouvenir)
        {
            CalculatedCount++;

            var queue = _prices[config];

            if (queue.Count > 0)
            {
                _lastPrices[config] = queue.Dequeue();
            }

            var units = _lastPrices[config];

            if (isSouvenir == true)
            {
                units *= SouvenirPriceMultiplier;
            }

            var price = MoneyMath.FromUnits(units);
            _pricesByFloat[floatValue] = price;

            return price;
        }

        public SkinPriceBounds GetPriceBounds(SkinConfig config, bool isStatTrak, bool isSouvenir)
        {
            return default;
        }

        public float RollFloat()
        {
            _floatCounter++;

            return _floatCounter * FloatStep;
        }

        public bool RollStatTrak(SkinConfig config)
        {
            return false;
        }

        public bool RollSouvenir(SkinConfig config)
        {
            return IsSouvenirRolled;
        }
    }
}
