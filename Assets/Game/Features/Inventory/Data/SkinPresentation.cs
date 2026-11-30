using Features.Skins.Configs;
using Shared.Economy;
using UnityEngine;

namespace Features.Inventory.Data
{
    public readonly struct SkinPresentation
    {
        public readonly SkinConfig Config;
        public readonly string Name;
        public readonly string WeaponName;
        public readonly string WearName;
        public readonly Color RarityColor;
        public readonly RarityVisual RarityVisual;
        public readonly Money SellPrice;
        public readonly bool IsStatTrak;
        public readonly bool IsSouvenir;

        public SkinPresentation(SkinConfig config, string name, string weaponName, string wearName, RarityVisual rarityVisual, Money sellPrice, bool isStatTrak, bool isSouvenir)
        {
            Config = config;
            Name = name;
            WeaponName = weaponName;
            WearName = wearName;
            RarityColor = rarityVisual.RarityMainColor;
            RarityVisual = rarityVisual;
            SellPrice = sellPrice;
            IsStatTrak = isStatTrak;
            IsSouvenir = isSouvenir;
        }
    }
}
