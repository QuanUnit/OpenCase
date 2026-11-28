using Features.Skins.Data;

namespace Features.Inventory.Data
{
    public readonly struct SkinPickerEntry
    {
        public readonly Skin Skin;
        public readonly Rarity Rarity;
        public readonly float Price;

        public SkinPickerEntry(Skin skin, Rarity rarity, float price)
        {
            Skin = skin;
            Rarity = rarity;
            Price = price;
        }
    }
}
