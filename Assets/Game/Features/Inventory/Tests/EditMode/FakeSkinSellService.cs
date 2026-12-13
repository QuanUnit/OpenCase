using System.Collections.Generic;
using Features.Inventory.Services;
using Features.Skins.Data;
using Shared.Economy;

namespace Features.Inventory.Tests.EditMode
{
    public class FakeSkinSellService : ISkinSellService
    {
        public readonly HashSet<Skin> UnsellableSkins = new HashSet<Skin>();
        public readonly List<IReadOnlyList<Skin>> SellAllCalls = new List<IReadOnlyList<Skin>>();

        public Money GetSellPrice(Skin skin)
        {
            return skin.Price;
        }

        public Money GetSellPrice(IReadOnlyList<Skin> skins)
        {
            var total = default(Money);

            foreach (var skin in skins)
            {
                total += skin.Price;
            }

            return total;
        }

        public bool CanSell(Skin skin)
        {
            return UnsellableSkins.Contains(skin) == false;
        }

        public Money Sell(Skin skin)
        {
            return skin.Price;
        }

        public Money SellAll(IReadOnlyList<Skin> skins)
        {
            SellAllCalls.Add(new List<Skin>(skins));

            return GetSellPrice(skins);
        }
    }
}
