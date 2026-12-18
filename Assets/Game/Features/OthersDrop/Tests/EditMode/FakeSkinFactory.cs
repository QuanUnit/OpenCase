using System.Collections.Generic;
using Features.Skins.Configs;
using Features.Skins.Data;
using Features.Skins.Services;
using Shared.Economy;
using Shared.Identifiers;

namespace Features.OthersDrop.Tests.EditMode
{
    public class FakeSkinFactory : ISkinFactory
    {
        private const float DefaultFloat = 1f;

        private readonly Queue<float> _floats = new Queue<float>();

        public void EnqueueFloat(float value)
        {
            _floats.Enqueue(value);
        }

        public Skin CreateRandom(SkinConfig config)
        {
            return Create(config, RollFloat(), false, false);
        }

        public Skin Create(SkinConfig config, float floatValue, bool isStatTrak, bool isSouvenir)
        {
            var price = CalculatePrice(config, floatValue, isStatTrak, isSouvenir);

            return new Skin(config.Id, EntityIds.CreateUnique<SkinInstanceId>(SkinInstanceId.EntityName), floatValue, price, isStatTrak, isSouvenir);
        }

        public Skin Restore(SkinConfig config, SkinInstanceId id, float floatValue, bool isStatTrak, bool isSouvenir)
        {
            return new Skin(config.Id, id, floatValue, CalculatePrice(config, floatValue, isStatTrak, isSouvenir), isStatTrak, isSouvenir);
        }

        public Money CalculatePrice(SkinConfig config, float floatValue, bool isStatTrak, bool isSouvenir)
        {
            return MoneyMath.FromUnits(config.Price.GetInRange(floatValue));
        }

        public SkinPriceBounds GetPriceBounds(SkinConfig config, bool isStatTrak, bool isSouvenir)
        {
            return default;
        }

        public float RollFloat()
        {
            if (_floats.Count > 0)
            {
                return _floats.Dequeue();
            }

            return DefaultFloat;
        }

        public bool RollStatTrak(SkinConfig config)
        {
            return false;
        }

        public bool RollSouvenir(SkinConfig config)
        {
            return false;
        }
    }
}
