using Features.Skins.Configs;
using Features.Skins.Data;
using Features.Skins.Services;
using Shared.Economy;
using Shared.Identifiers;

namespace Features.OthersDrop.Tests.EditMode
{
    public class FakeSkinFactory : ISkinFactory
    {
        private const float DefaultFloat = 0.1f;

        public Skin CreateRandom(SkinConfig config)
        {
            return Create(config, DefaultFloat, false, false);
        }

        public Skin Create(SkinConfig config, float floatValue, bool isStatTrak, bool isSouvenir)
        {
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

        public float RollFloat()
        {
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
