using System;
using Features.Skins.Configs;
using Features.Skins.Data;
using Features.Skins.Services;
using Shared.Economy;

namespace Features.Saves.Tests.EditMode
{
    public class FakeSkinFactory : ISkinFactory
    {
        public Skin CreateRandom(SkinConfig config)
        {
            throw new NotSupportedException();
        }

        public Skin Create(SkinConfig config, float floatValue, bool isStatTrak, bool isSouvenir)
        {
            throw new NotSupportedException();
        }

        public Skin Restore(SkinConfig config, SkinInstanceId id, float floatValue, bool isStatTrak, bool isSouvenir)
        {
            return new Skin(config.Id, id, floatValue, new Money(100), isStatTrak, isSouvenir);
        }

        public Money CalculatePrice(SkinConfig config, float floatValue, bool isStatTrak, bool isSouvenir)
        {
            throw new NotSupportedException();
        }

        public SkinPriceBounds GetPriceBounds(SkinConfig config, bool isStatTrak, bool isSouvenir)
        {
            return default;
        }

        public float RollFloat()
        {
            throw new NotSupportedException();
        }

        public bool RollStatTrak(SkinConfig config)
        {
            throw new NotSupportedException();
        }

        public bool RollSouvenir(SkinConfig config)
        {
            throw new NotSupportedException();
        }
    }
}
