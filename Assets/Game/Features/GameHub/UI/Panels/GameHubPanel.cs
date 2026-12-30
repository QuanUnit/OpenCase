using System;
using Shared.UI.Effects;
using Features.Cases.UI.Panels;
using Features.Clicker.UI.Panels;
using Features.Contracts.UI.Panels;
using Features.Inventory.UI.Panels;
using Features.Levels.UI.Panels;
using Features.OthersDrop.UI.Panels;
using Features.Settings.UI.Panels;
using Features.Showcase.UI.Panels;
using Features.Upgrade.UI.Panels;
using QCore.UISystem.Panels;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.GameHub.UI.Panels
{
    public class GameHubPanel : Panel
    {
        public event Action<GameHubTab> TabClicked;
        public event Action ProfileClicked;
        
        public CasesSubPanel CasesSubPanel => _casesSubPanel;
        public InventorySubPanel InventorySubPanel => _inventorySubPanel;
        public ClickerSubPanel ClickerSubPanel => _clickerSubPanel;
        public UpgradeSubPanel UpgradeSubPanel => _upgradeSubPanel;
        public ContractSubPanel ContractSubPanel => _contractSubPanel;
        public ShowcaseSubPanel ShowcaseSubPanel => _showcaseSubPanel;
        public OthersDropBar OthersDropBar => _othersDropBar;
        public SettingsPanel SettingsPanel => _settingsPanel;
        public LevelUpPopup LevelUpPopup => _levelUpPopup;
        public ProfilePopup ProfilePopup => _profilePopup;
        public LevelBadgeView LevelBadge => _levelBadge;
        
        [Header("Buttons")]
        [SerializeField] private Button _casesButton;
        [SerializeField] private Button _inventoryButonl;
        [SerializeField] private Button _earnButton;
        [SerializeField] private Button _upgradeButton;
        [SerializeField] private Button _contractsButton;
        [SerializeField] private Button _showcaseButton;
        [SerializeField] private GameObject _showcaseBadge;
        [SerializeField] private GameObject _casesBadge;
        [SerializeField] private TMP_Text _casesBadgeText;
        [SerializeField] private Button _profileButton;
        [SerializeField] private TabIndicator _tabIndicator;
        
        [Header("Sub Panels")]
        [SerializeField] private CasesSubPanel _casesSubPanel;
        [SerializeField] private InventorySubPanel _inventorySubPanel;
        [SerializeField] private ClickerSubPanel _clickerSubPanel;
        [SerializeField] private UpgradeSubPanel _upgradeSubPanel;
        [SerializeField] private ContractSubPanel _contractSubPanel;
        [SerializeField] private ShowcaseSubPanel _showcaseSubPanel;

        [Header("Popups")]
        [SerializeField] private SettingsPanel _settingsPanel;
        [SerializeField] private LevelUpPopup _levelUpPopup;
        [SerializeField] private ProfilePopup _profilePopup;

        [Header("Hub elements")] 
        [SerializeField] private OthersDropBar _othersDropBar;
        [SerializeField] private NumberCounter _softCurrencyCounter;
        [SerializeField] private LevelBadgeView _levelBadge;

        
        private void OnEnable()
        {
            _casesButton.onClick.AddListener(CasesButtonClickHandle);
            _inventoryButonl.onClick.AddListener(InventoryButtonClickHandle);
            _earnButton.onClick.AddListener(EarnButtonClickHandle);
            _upgradeButton.onClick.AddListener(UpgradeButtonClickHandle);
            _contractsButton.onClick.AddListener(ContractsButtonClickHandle);
            _showcaseButton.onClick.AddListener(ShowcaseButtonClickHandle);
            _profileButton.onClick.AddListener(ProfileButtonClickHandle);
        }

        public void SetSoftCurrency(float value)
        {
            _softCurrencyCounter.SetValue(value);
        }

        public void SetShowcaseBadge(bool isVisible)
        {
            _showcaseBadge.SetActive(isVisible);
        }

        public void SetCasesBadge(int count)
        {
            _casesBadge.SetActive(count > 0);
            _casesBadgeText.text = count.ToString();
        }

        public void CloseDropdowns()
        {
            _upgradeSubPanel.SkinPicker.CloseDropdowns();
            _contractSubPanel.SkinPicker.CloseDropdowns();
        }

        public void SetActiveTab(GameHubTab tab)
        {
            var index = (int)tab;

            if (_tabIndicator.gameObject.activeSelf == false)
            {
                _tabIndicator.gameObject.SetActive(true);
                _tabIndicator.SelectImmediately(index);
                return;
            }

            _tabIndicator.Select(index);
        }

        private void CasesButtonClickHandle()
        {
            TabClicked?.Invoke(GameHubTab.Cases);
        }

        private void InventoryButtonClickHandle()
        {
            TabClicked?.Invoke(GameHubTab.Inventory);
        }

        private void EarnButtonClickHandle()
        {
            TabClicked?.Invoke(GameHubTab.Earn);
        }

        private void UpgradeButtonClickHandle()
        {
            TabClicked?.Invoke(GameHubTab.Upgrade);
        }

        private void ContractsButtonClickHandle()
        {
            TabClicked?.Invoke(GameHubTab.Contracts);
        }

        private void ShowcaseButtonClickHandle()
        {
            TabClicked?.Invoke(GameHubTab.Showcase);
        }

        private void ProfileButtonClickHandle()
        {
            ProfileClicked?.Invoke();
        }

        private void OnDisable()
        {
            _casesButton.onClick.RemoveListener(CasesButtonClickHandle);
            _inventoryButonl.onClick.RemoveListener(InventoryButtonClickHandle);
            _earnButton.onClick.RemoveListener(EarnButtonClickHandle);
            _upgradeButton.onClick.RemoveListener(UpgradeButtonClickHandle);
            _contractsButton.onClick.RemoveListener(ContractsButtonClickHandle);
            _showcaseButton.onClick.RemoveListener(ShowcaseButtonClickHandle);
            _profileButton.onClick.RemoveListener(ProfileButtonClickHandle);
        }
    }
}
