using Features.Skins.Configs;
using Features.Skins.Data;
using Features.Skins.Services;
using Shared.Identifiers;

namespace Features.Contracts.Tests.EditMode
{
    public class FakeSkinFactory : ISkinFactory
    {
        public SkinConfig LastConfig { get; private set; }
        public float LastFloatValue { get; private set; }
        public bool LastIsStatTrak { get; private set; }

        public Skin CreateRandom(SkinConfig config)
        {
            return Create(config, 0.1f, false);
        }

        public Skin Create(SkinConfig config, float floatValue, bool isStatTrak)
        {
            LastConfig = config;
            LastFloatValue = floatValue;
            LastIsStatTrak = isStatTrak;

            return new Skin(config.Id, EntityIds.CreateUnique<SkinInstanceId>(SkinInstanceId.EntityName), floatValue, 0f, isStatTrak, false);
        }

        public Skin Restore(SkinConfig config, SkinInstanceId id, float floatValue, bool isStatTrak, bool isSouvenir)
        {
            return new Skin(config.Id, id, floatValue, 0f, isStatTrak, isSouvenir);
        }
    }
}
