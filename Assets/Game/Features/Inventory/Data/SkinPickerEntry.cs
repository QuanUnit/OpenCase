using Features.Skins.Data;
using Shared.Economy;

namespace Features.Inventory.Data
{
    public readonly struct SkinPickerEntry
    {
        public readonly Skin Skin;
        public readonly Rarity Rarity;
        public readonly Money Price;

        public SkinPickerEntry(Skin skin, Rarity rarity, Money price)
        {
            Skin = skin;
            Rarity = rarity;
            Price = price;
        }
    }
}
