using Features.Cases.UI.Panels;
using Features.Inventory.UI.Panels;
using Features.OthersDrop.UI.Panels;
using Features.GameHub.UI.Panels;
using Features.Settings.UI.Panels;
using QCore.UISystem.Panels;
using QCore.UISystem.Presenters;
using QCore.UISystem.Services;
using Features.Wallet.Services;
using Shared.Economy;
using Shared.Lifecycle;

namespace Features.GameHub.UI.Presenters
{
    public class GameHubPanelPresenter : PanelPresenter<GameHubPanel>
    {
        private readonly IUIPanelsService _panelsService;
        private readonly IWallet<Money> _wallet;
        private readonly ISaveCheckpoint _saveCheckpoint;
        
        private Panel _openedChildPanel;

        public GameHubPanelPresenter(IUIPanelsService panelsService, IWallet<Money> wallet, ISaveCheckpoint saveCheckpoint)
        {
            _panelsService = panelsService;
            _wallet = wallet;
            _saveCheckpoint = saveCheckpoint;
        }
        
        protected override void StartPresentingInternal()
        {
            Panel.CasesClickHandle += CasesClickHandle;
            Panel.InventoryClickHandle += InventoryClickHandle;
            Panel.EarnClickHandle += EarnClickHandle;
            Panel.UpgradeClickHandle += UpgradeClickHandle;
            Panel.ContractsClickHandle += ContractsClickHandle;
            Panel.ProfileClickHandle += ProfileClickHandle;

            _wallet.Changed += WalletChangeHandle;
            
            Panel.SetSoftCurrency(_wallet.Current.ToUnits());

            _panelsService.Open(() => Panel.OthersDropBar);

            OpenCasesTab();
        }

        private void WalletChangeHandle(IWallet<Money> sender, Money delta, Money current)
        {
            Panel.SetSoftCurrency(current.ToUnits());
        }

        private void InventoryClickHandle()
        {
            CloseActiveChildPanel();
            Panel.SetActiveTab(GameHubTab.Inventory);
            
            var data = _panelsService.Open(() => Panel.InventorySubPanel);
            _openedChildPanel = data.Panel;
        }

        private void CasesClickHandle()
        {
            OpenCasesTab();
        }

        private void OpenCasesTab()
        {
            CloseActiveChildPanel();
            Panel.SetActiveTab(GameHubTab.Cases);
            
            var data = _panelsService.Open(() => Panel.CasesSubPanel);
            _openedChildPanel = data.Panel;
        }

        private void EarnClickHandle()
        {
            CloseActiveChildPanel();
            Panel.SetActiveTab(GameHubTab.Earn);

            var data = _panelsService.Open(() => Panel.ClickerSubPanel);
            _openedChildPanel = data.Panel;
        }

        private void UpgradeClickHandle()
        {
            CloseActiveChildPanel();
            Panel.SetActiveTab(GameHubTab.Upgrade);

            var data = _panelsService.Open(() => Panel.UpgradeSubPanel);
            _openedChildPanel = data.Panel;
        }

        private void ContractsClickHandle()
        {
            CloseActiveChildPanel();
            Panel.SetActiveTab(GameHubTab.Contracts);

            var data = _panelsService.Open(() => Panel.ContractSubPanel);
            _openedChildPanel = data.Panel;
        }

        private void ProfileClickHandle()
        {
            _panelsService.Open(() => Panel.SettingsPanel);
        }

        private void CloseActiveChildPanel()
        {
            _saveCheckpoint.Request();

            if (_openedChildPanel != null)
            {
                _panelsService.Close(_openedChildPanel.GetType());
            }
        }

        protected override void StopPresentingInternal()
        {
            Panel.CasesClickHandle -= CasesClickHandle;
            Panel.InventoryClickHandle -= InventoryClickHandle;
            Panel.EarnClickHandle -= EarnClickHandle;
            Panel.UpgradeClickHandle -= UpgradeClickHandle;
            Panel.ContractsClickHandle -= ContractsClickHandle;
            Panel.ProfileClickHandle -= ProfileClickHandle;
            _wallet.Changed -= WalletChangeHandle;

            CloseActiveChildPanel();
            
            _panelsService.Close<SettingsPanel>();
            _panelsService.Close<OthersDropBar>();
        }
    }
}