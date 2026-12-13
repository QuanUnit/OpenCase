using System.Collections.Generic;
using Features.Inventory.Services;
using Features.Skins.Data;
using Shared.Economy;

namespace Features.Inventory.Data
{
    public class SkinRevealSession
    {
        public int Count => _entries.Count;
        public Money SoldTotal { get; private set; }

        private readonly List<Entry> _entries = new List<Entry>();

        public SkinRevealSession(IReadOnlyList<Skin> skins, IReadOnlyList<Money> sellPrices)
        {
            for (var index = 0; index < skins.Count; index++)
            {
                _entries.Add(new Entry(skins[index], sellPrices[index]));
            }
        }

        public Skin GetSkin(int index)
        {
            return _entries[index].Skin;
        }

        public bool IsSold(int index)
        {
            return _entries[index].IsSold;
        }

        public void MarkSold(int index, Money amount)
        {
            _entries[index].IsSold = true;
            SoldTotal += amount;
        }

        public IReadOnlyList<SkinRevealSale> SellUnsold(ISkinSellService skinSellService)
        {
            var sales = new List<SkinRevealSale>();
            var skins = new List<Skin>();

            for (var index = 0; index < _entries.Count; index++)
            {
                var entry = _entries[index];

                if (entry.IsSold == true || skinSellService.CanSell(entry.Skin) == false)
                {
                    continue;
                }

                sales.Add(new SkinRevealSale(index, skinSellService.GetSellPrice(entry.Skin)));
                skins.Add(entry.Skin);
            }

            skinSellService.SellAll(skins);

            foreach (var sale in sales)
            {
                MarkSold(sale.Index, sale.Amount);
            }

            return sales;
        }

        public IReadOnlyList<int> GetUnsoldIndices()
        {
            var indices = new List<int>();

            for (var index = 0; index < _entries.Count; index++)
            {
                if (_entries[index].IsSold == false)
                {
                    indices.Add(index);
                }
            }

            return indices;
        }

        public IReadOnlyList<Skin> GetUnsoldSkins()
        {
            var skins = new List<Skin>();

            foreach (var entry in _entries)
            {
                if (entry.IsSold == false)
                {
                    skins.Add(entry.Skin);
                }
            }

            return skins;
        }

        public int GetBestIndex()
        {
            var bestIndex = 0;

            for (var index = 1; index < _entries.Count; index++)
            {
                if (_entries[index].SellPrice > _entries[bestIndex].SellPrice)
                {
                    bestIndex = index;
                }
            }

            return bestIndex;
        }

        private class Entry
        {
            public readonly Skin Skin;
            public readonly Money SellPrice;
            public bool IsSold;

            public Entry(Skin skin, Money sellPrice)
            {
                Skin = skin;
                SellPrice = sellPrice;
            }
        }
    }
}
