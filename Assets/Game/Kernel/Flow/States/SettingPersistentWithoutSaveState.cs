using Features.Inventory.Services;
using Features.Wallet.Configs;
using Features.Wallet.Services;
using QCore.StateMachine.States;
using Shared.Economy;

namespace Kernel.Flow.States
{
    public class SettingPersistentWithoutSaveState : State
    {
        private readonly SoftCurrencyWalletConfig _softCurrencyWalletConfig;
        private readonly IWallet<Money> _wallet;
        private readonly IInventoryService _inventoryService;

        public SettingPersistentWithoutSaveState(SoftCurrencyWalletConfig softCurrencyWalletConfig, IWallet<Money> wallet, IInventoryService inventoryService)
        {
            _softCurrencyWalletConfig = softCurrencyWalletConfig;
            _wallet = wallet;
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
            if (_wallet.Current > default(Money))
            {
                _wallet.Spend(_wallet.Current);
            }

            var defaultValue = MoneyMath.FromUnits(_softCurrencyWalletConfig.DefaultValue);

            if (defaultValue > default(Money))
            {
                _wallet.Add(defaultValue);
            }
        }

        private void ClearInventory()
        {
            _inventoryService.Clear();
        }
    }
}
