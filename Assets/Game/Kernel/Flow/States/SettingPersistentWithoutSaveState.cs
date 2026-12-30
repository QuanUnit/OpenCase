using Features.Cases.Services;
using Features.Inventory.Services;
using Features.Levels.Services;
using Features.Showcase.Services;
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
        private readonly IShowcaseService _showcaseService;
        private readonly IFreeCaseOpeningsService _freeCaseOpeningsService;
        private readonly ILevelService _levelService;

        public SettingPersistentWithoutSaveState(SoftCurrencyWalletConfig softCurrencyWalletConfig, IWallet<Money> wallet, IInventoryService inventoryService, IShowcaseService showcaseService, IFreeCaseOpeningsService freeCaseOpeningsService, ILevelService levelService)
        {
            _softCurrencyWalletConfig = softCurrencyWalletConfig;
            _wallet = wallet;
            _inventoryService = inventoryService;
            _showcaseService = showcaseService;
            _freeCaseOpeningsService = freeCaseOpeningsService;
            _levelService = levelService;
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
            _showcaseService.Reset();
            _freeCaseOpeningsService.Reset();
            _levelService.Reset();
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
