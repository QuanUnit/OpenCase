using System.Linq;
using Features.Inventory.Services;
using Features.Wallet.Configs;
using Features.Wallet.Services;
using QCore.StateMachine.States;

namespace Kernel.Flow.States
{
    public class SettingPersistentWithoutSaveState : State
    {
        private readonly SoftCurrencyWalletConfig _softCurrencyWalletConfig;
        private readonly SoftCurrencyWallet _softCurrencyWallet;
        private readonly IInventoryService _inventoryService;

        public SettingPersistentWithoutSaveState(SoftCurrencyWalletConfig softCurrencyWalletConfig, SoftCurrencyWallet softCurrencyWallet, IInventoryService inventoryService)
        {
            _softCurrencyWalletConfig = softCurrencyWalletConfig;
            _softCurrencyWallet = softCurrencyWallet;
            _inventoryService = inventoryService;
        }

        public override void Enter()
        {
            Apply();

            StateMachine.EnterState<LoadingAssetsState>();
        }

        public void Apply()
        {
            ResetBalance();
            ClearInventory();
        }

        private void ResetBalance()
        {
            if (_softCurrencyWallet.Currency > 0f)
            {
                _softCurrencyWallet.Spend(_softCurrencyWallet.Currency);
            }

            if (_softCurrencyWalletConfig.DefaultValue > 0f)
            {
                _softCurrencyWallet.Add(_softCurrencyWalletConfig.DefaultValue);
            }
        }

        private void ClearInventory()
        {
            var skins = _inventoryService.AllSkins.ToList();

            foreach (var skin in skins)
            {
                _inventoryService.Remove(skin);
            }
        }
    }
}
