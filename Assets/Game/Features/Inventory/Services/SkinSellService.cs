using System.Collections.Generic;
using System.Linq;
using Features.Skins.Data;
using Features.Wallet.Services;
using Shared.Economy;

namespace Features.Inventory.Services
{
    public class SkinSellService : ISkinSellService
    {
        private readonly IInventoryService _inventoryService;
        private readonly IWallet<Money> _wallet;
        private readonly ISkinLockService _skinLockService;

        public SkinSellService(IInventoryService inventoryService, IWallet<Money> wallet, ISkinLockService skinLockService)
        {
            _inventoryService = inventoryService;
            _wallet = wallet;
            _skinLockService = skinLockService;
        }

        public Money GetSellPrice(Skin skin)
        {
            return skin.Price;
        }

        public Money GetSellPrice(IReadOnlyList<Skin> skins)
        {
            return MoneyMath.Sum(skins.Select(GetSellPrice));
        }

        public bool CanSell(Skin skin)
        {
            return _inventoryService.TryGet(skin.Id, out _) == true && _skinLockService.IsLocked(skin.Id) == false;
        }

        public Money Sell(Skin skin)
        {
            if (CanSell(skin) == false)
            {
                return default(Money);
            }

            _inventoryService.Remove(skin);

            var amount = GetSellPrice(skin);

            AddToWallet(amount);

            return amount;
        }

        public Money SellAll(IReadOnlyList<Skin> skins)
        {
            var sellableSkins = skins.Where(CanSell).ToList();
            var soldSkins = _inventoryService.RemoveRange(sellableSkins);

            var amount = GetSellPrice(soldSkins);

            AddToWallet(amount);

            return amount;
        }

        private void AddToWallet(Money amount)
        {
            if (amount > default(Money))
            {
                _wallet.Add(amount);
            }
        }
    }
}
