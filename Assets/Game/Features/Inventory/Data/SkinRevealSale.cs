using Shared.Economy;

namespace Features.Inventory.Data
{
    public readonly struct SkinRevealSale
    {
        public readonly int Index;
        public readonly Money Amount;

        public SkinRevealSale(int index, Money amount)
        {
            Index = index;
            Amount = amount;
        }
    }
}
