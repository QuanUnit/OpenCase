using Features.Skins.Configs;
using Features.Skins.Data;
using Features.Skins.Services;
using Shared.Economy;
using Shared.Identifiers;

namespace Features.Contracts.Tests.EditMode
{
    public class FakeSkinFactory : ISkinFactory
    {
        public float StatTrakMultiplier = 1f;
        public SkinConfig LastConfig { get; private set; }
        public float LastFloatValue { get; private set; }
        public bool LastIsStatTrak { get; private set; }

        public Skin CreateRandom(SkinConfig config)
        {
            return Create(config, 0.1f, false, false);
        }

        public Skin Create(SkinConfig config, float floatValue, bool isStatTrak, bool isSouvenir)
        {
            LastConfig = config;
            LastFloatValue = floatValue;
            LastIsStatTrak = isStatTrak;

            return new Skin(config.Id, EntityIds.CreateUnique<SkinInstanceId>(SkinInstanceId.EntityName), floatValue, default(Money), isStatTrak, isSouvenir);
        }

        public Skin Restore(SkinConfig config, SkinInstanceId id, float floatValue, bool isStatTrak, bool isSouvenir)
        {
            return new Skin(config.Id, id, floatValue, default(Money), isStatTrak, isSouvenir);
        }

        public Money CalculatePrice(SkinConfig config, float floatValue, bool isStatTrak, bool isSouvenir)
        {
            return default(Money);
        }

        public SkinPriceBounds GetPriceBounds(SkinConfig config, bool isStatTrak, bool isSouvenir)
        {
            var multiplier = isStatTrak == true ? StatTrakMultiplier : 1f;

            return new SkinPriceBounds(MoneyMath.FromUnits(config.Price.MinPrice * multiplier), MoneyMath.FromUnits(config.Price.MaxPrice * multiplier));
        }

        public float RollFloat()
        {
            return 0.1f;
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
