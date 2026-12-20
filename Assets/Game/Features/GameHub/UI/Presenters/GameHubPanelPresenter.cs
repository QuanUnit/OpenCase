using System;
using System.Collections.Generic;
using Features.OthersDrop.UI.Panels;
using Features.GameHub.UI.Panels;
using Features.Settings.UI.Panels;
using Features.Showcase.Services;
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
        private readonly IShowcaseService _showcaseService;

        private Dictionary<GameHubTab, Func<Panel>> _tabPanelGetters;
        private Panel _openedChildPanel;

        public GameHubPanelPresenter(IUIPanelsService panelsService, IWallet<Money> wallet, ISaveCheckpoint saveCheckpoint, IShowcaseService showcaseService)
        {
            _panelsService = panelsService;
            _wallet = wallet;
            _saveCheckpoint = saveCheckpoint;
            _showcaseService = showcaseService;
        }
        
        protected override void StartPresentingInternal()
        {
            _tabPanelGetters = new Dictionary<GameHubTab, Func<Panel>>
            {
                { GameHubTab.Cases, () => Panel.CasesSubPanel },
                { GameHubTab.Inventory, () => Panel.InventorySubPanel },
                { GameHubTab.Earn, () => Panel.ClickerSubPanel },
                { GameHubTab.Upgrade, () => Panel.UpgradeSubPanel },
                { GameHubTab.Contracts, () => Panel.ContractSubPanel },
                { GameHubTab.Showcase, () => Panel.ShowcaseSubPanel },
            };

            Panel.TabClicked += TabClickHandle;
            Panel.ProfileClicked += ProfileClickHandle;

            _wallet.Changed += WalletChangeHandle;
            _showcaseService.BankChanged += ShowcaseBankChangeHandle;
            _showcaseService.SlotsChanged += ShowcaseSlotsChangeHandle;
            
            Panel.SetSoftCurrency(_wallet.Current.ToUnits());
            RefreshShowcaseBadge();

            _panelsService.Open(() => Panel.OthersDropBar);

            OpenTab(GameHubTab.Cases);
        }

        private void WalletChangeHandle(IWallet<Money> sender, Money delta, Money current)
        {
            Panel.SetSoftCurrency(current.ToUnits());
        }

        private void ShowcaseBankChangeHandle()
        {
            RefreshShowcaseBadge();
        }

        private void ShowcaseSlotsChangeHandle()
        {
            RefreshShowcaseBadge();
        }

        private void RefreshShowcaseBadge()
        {
            Panel.SetShowcaseBadge(_showcaseService.IsBankBadgeVisible);
        }

        private void TabClickHandle(GameHubTab tab)
        {
            OpenTab(tab);
        }

        private void OpenTab(GameHubTab tab)
        {
            if (_openedChildPanel != null)
            {
                _saveCheckpoint.Request();
            }

            CloseActiveChildPanel();
            Panel.SetActiveTab(tab);

            var data = _panelsService.Open(_tabPanelGetters[tab]);
            _openedChildPanel = data.Panel;
        }

        private void ProfileClickHandle()
        {
            _panelsService.Open(() => Panel.SettingsPanel);
        }

        private void CloseActiveChildPanel()
        {
            if (_openedChildPanel != null)
            {
                _panelsService.Close(_openedChildPanel.GetType());
            }
        }

        protected override void StopPresentingInternal()
        {
            Panel.TabClicked -= TabClickHandle;
            Panel.ProfileClicked -= ProfileClickHandle;
            _wallet.Changed -= WalletChangeHandle;
            _showcaseService.BankChanged -= ShowcaseBankChangeHandle;
            _showcaseService.SlotsChanged -= ShowcaseSlotsChangeHandle;

            CloseActiveChildPanel();
            
            _panelsService.Close<SettingsPanel>();
            _panelsService.Close<OthersDropBar>();
        }
    }
}