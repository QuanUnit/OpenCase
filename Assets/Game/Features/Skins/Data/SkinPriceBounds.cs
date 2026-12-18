using Shared.Economy;

namespace Features.Skins.Data
{
    public readonly struct SkinPriceBounds
    {
        public readonly Money Min;
        public readonly Money Max;

        public SkinPriceBounds(Money min, Money max)
        {
            Min = min;
            Max = max;
        }
    }
}
