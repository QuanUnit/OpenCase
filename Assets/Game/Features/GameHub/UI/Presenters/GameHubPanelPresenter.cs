using System;
using System.Collections.Generic;
using Features.Cases.Services;
using Features.Levels.Data;
using Features.Levels.Services;
using Features.Levels.UI.Panels;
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
using UnityEngine;

namespace Features.GameHub.UI.Presenters
{
    public class GameHubPanelPresenter : PanelPresenter<GameHubPanel>
    {
        private readonly IUIPanelsService _panelsService;
        private readonly IWallet<Money> _wallet;
        private readonly ISaveCheckpoint _saveCheckpoint;
        private readonly IShowcaseService _showcaseService;
        private readonly ILevelService _levelService;
        private readonly LevelAnnouncer _levelAnnouncer;
        private readonly IFreeCaseOpeningsService _freeCaseOpeningsService;
        private readonly IRevealGate _revealGate;

        private Dictionary<GameHubTab, Func<Panel>> _tabPanelGetters;
        private Panel _openedChildPanel;
        private LevelUpRequest _levelUpRequest;
        private int _shownFreeOpenings;

        public GameHubPanelPresenter(IUIPanelsService panelsService, IWallet<Money> wallet, ISaveCheckpoint saveCheckpoint, IShowcaseService showcaseService, ILevelService levelService, LevelAnnouncer levelAnnouncer, IFreeCaseOpeningsService freeCaseOpeningsService, IRevealGate revealGate)
        {
            _panelsService = panelsService;
            _wallet = wallet;
            _saveCheckpoint = saveCheckpoint;
            _showcaseService = showcaseService;
            _levelService = levelService;
            _levelAnnouncer = levelAnnouncer;
            _freeCaseOpeningsService = freeCaseOpeningsService;
            _revealGate = revealGate;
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
            Panel.ProfilePopup.SettingsClicked += SettingsClickHandle;
            Panel.LevelUpPopup.OpenNowClicked += OpenNowClickHandle;

            _wallet.Changed += WalletChangeHandle;
            _showcaseService.BankChanged += ShowcaseBankChangeHandle;
            _showcaseService.SlotsChanged += ShowcaseSlotsChangeHandle;
            _levelAnnouncer.Ready += LevelNoticeReadyHandle;
            _freeCaseOpeningsService.Changed += FreeOpeningsChangeHandle;
            _revealGate.Opened += RevealGateOpenHandle;
            
            Panel.SetSoftCurrency(_wallet.Current.ToUnits());
            RefreshShowcaseBadge();
            ShowFreeOpenings(_freeCaseOpeningsService.TotalCount);
            Panel.LevelBadge.SetLevel(_levelService.Level);
            Panel.LevelBadge.SetProgress(GetLevelProgress());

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

        private void FreeOpeningsChangeHandle()
        {
            var total = _freeCaseOpeningsService.TotalCount;

            ShowFreeOpenings(_revealGate.IsOpen == true ? total : Mathf.Min(_shownFreeOpenings, total));
        }

        private void RevealGateOpenHandle()
        {
            ShowFreeOpenings(_freeCaseOpeningsService.TotalCount);
        }

        private void ShowFreeOpenings(int count)
        {
            _shownFreeOpenings = count;
            Panel.SetCasesBadge(count);
        }

        private float GetLevelProgress()
        {
            return (float)_levelService.LevelExperience / _levelService.LevelExperienceSize;
        }

        private void LevelNoticeReadyHandle(LevelNotice notice)
        {
            Panel.LevelBadge.PlayGain(notice.Experience);
            Panel.LevelBadge.PlayProgress(_levelService.Level, GetLevelProgress());

            if (notice.LevelUps.Count == 0)
            {
                return;
            }

            _levelUpRequest = new LevelUpRequest(notice.LevelUps);

            Panel.CloseDropdowns();
            _panelsService.Close<ProfilePopup>();
            _panelsService.Close<SettingsPanel>();
            _panelsService.OpenWithPayload(() => Panel.LevelUpPopup, _levelUpRequest);
        }

        private void OpenNowClickHandle()
        {
            _panelsService.Close<LevelUpPopup>();

            OpenTab(GameHubTab.Cases);
            Panel.CasesSubPanel.RequestOpenCase(_levelUpRequest.Last.Reward.CaseId);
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
            _panelsService.Open(() => Panel.ProfilePopup);
        }

        private void SettingsClickHandle()
        {
            _panelsService.Close<ProfilePopup>();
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
            Panel.ProfilePopup.SettingsClicked -= SettingsClickHandle;
            Panel.LevelUpPopup.OpenNowClicked -= OpenNowClickHandle;
            _wallet.Changed -= WalletChangeHandle;
            _showcaseService.BankChanged -= ShowcaseBankChangeHandle;
            _showcaseService.SlotsChanged -= ShowcaseSlotsChangeHandle;
            _levelAnnouncer.Ready -= LevelNoticeReadyHandle;
            _freeCaseOpeningsService.Changed -= FreeOpeningsChangeHandle;
            _revealGate.Opened -= RevealGateOpenHandle;
            _levelAnnouncer.Clear();

            CloseActiveChildPanel();
            
            _panelsService.Close<LevelUpPopup>();
            _panelsService.Close<ProfilePopup>();
            _panelsService.Close<SettingsPanel>();
            _panelsService.Close<OthersDropBar>();
        }
    }
}