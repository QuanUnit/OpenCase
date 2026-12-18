using Features.Skins.Configs;
using Features.Skins.Data;
using Shared.Economy;

namespace Features.Skins.Services
{
    public interface ISkinFactory
    {
        public Skin CreateRandom(SkinConfig config);

        public Skin Create(SkinConfig config, float floatValue, bool isStatTrak, bool isSouvenir);

        public Skin Restore(SkinConfig config, SkinInstanceId id, float floatValue, bool isStatTrak, bool isSouvenir);

        public Money CalculatePrice(SkinConfig config, float floatValue, bool isStatTrak, bool isSouvenir);

        public SkinPriceBounds GetPriceBounds(SkinConfig config, bool isStatTrak, bool isSouvenir);

        public float RollFloat();

        public bool RollStatTrak(SkinConfig config);

        public bool RollSouvenir(SkinConfig config);
    }
}
