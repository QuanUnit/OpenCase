using System.Collections.Generic;
using Features.Skins.Data;
using Shared.Economy;

namespace Features.Inventory.Services
{
    public interface ISkinSellService
    {
        public Money GetSellPrice(Skin skin);
        public Money GetSellPrice(IReadOnlyList<Skin> skins);
        public bool CanSell(Skin skin);
        public Money Sell(Skin skin);
        public Money SellAll(IReadOnlyList<Skin> skins);
    }
}
