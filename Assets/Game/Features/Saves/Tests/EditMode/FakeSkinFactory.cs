using System;
using Features.Skins.Configs;
using Features.Skins.Data;
using Features.Skins.Services;

namespace Features.Saves.Tests.EditMode
{
    public class FakeSkinFactory : ISkinFactory
    {
        public Skin CreateRandom(SkinConfig config)
        {
            throw new NotSupportedException();
        }

        public Skin Create(SkinConfig config, float floatValue, bool isStatTrak)
        {
            throw new NotSupportedException();
        }

        public Skin Restore(SkinConfig config, SkinInstanceId id, float floatValue, bool isStatTrak, bool isSouvenir)
        {
            return new Skin(config.Id, id, floatValue, 1f, isStatTrak, isSouvenir);
        }
    }
}
