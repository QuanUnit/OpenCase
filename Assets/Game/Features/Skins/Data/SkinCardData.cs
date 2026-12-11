using Features.Skins.Configs;
using Shared.ContentLoading;
using Shared.Economy;

namespace Features.Skins.Data
{
    public readonly struct SkinCardData
    {
        public readonly SkinConfig Config;
        public readonly ContentImageSource Icon;
        public readonly string WeaponName;
        public readonly string Name;
        public readonly string WearShortName;
        public readonly string WearName;
        public readonly bool HasFloat;
        public readonly float FloatValue;
        public readonly Rarity Rarity;
        public readonly RarityVisual RarityVisual;
        public readonly SkinCardLoudness Loudness;
        public readonly bool HasPrice;
        public readonly Money Price;
        public readonly bool IsStatTrak;
        public readonly bool IsSouvenir;

        public SkinFinish Finish => SkinFinishRules.Resolve(IsStatTrak, IsSouvenir);

        public SkinCardData(
            SkinConfig config,
            ContentImageSource icon,
            string weaponName,
            string name,
            string wearShortName,
            string wearName,
            bool hasFloat,
            float floatValue,
            Rarity rarity,
            RarityVisual rarityVisual,
            SkinCardLoudness loudness,
            bool hasPrice,
            Money price,
            bool isStatTrak,
            bool isSouvenir)
        {
            Config = config;
            Icon = icon;
            WeaponName = weaponName;
            Name = name;
            WearShortName = wearShortName;
            WearName = wearName;
            HasFloat = hasFloat;
            FloatValue = floatValue;
            Rarity = rarity;
            RarityVisual = rarityVisual;
            Loudness = loudness;
            HasPrice = hasPrice;
            Price = price;
            IsStatTrak = isStatTrak;
            IsSouvenir = isSouvenir;
        }
    }
}
