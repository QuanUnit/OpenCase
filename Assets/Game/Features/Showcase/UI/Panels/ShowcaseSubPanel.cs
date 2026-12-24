using System;
using System.Collections.Generic;
using Features.Inventory.UI.Panels;
using Features.Showcase.Data;
using Features.Skins.Data;
using QCore.UISystem.Panels;
using Shared.Tools.Pooling;
using Shared.UI.Effects;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Showcase.UI.Panels
{
    public class ShowcaseSubPanel : Panel
    {
        public event Action<int> SlotClicked;
        public event Action CollectClicked;
        public event Action BankOpenClicked;
        public event Action BankCloseClicked;
        public event Action BankUpgradeClicked;
        public event Action PickerCloseClicked;
        public event Action PickerConfirmClicked;
        public event Action PickerRemoveClicked;

        public SkinPicker SkinPicker => _pickerPopup.SkinPicker;
        public bool IsPickerShown => _pickerPopup.IsShown;
        public bool IsBankPopupShown => _bankPopup.IsShown;

        [Header("Header")]
        [SerializeField] private TMP_Text _slotsCountText;
        [SerializeField] private string _slotsCountFormat = "{0} / {1} FILLED · {1} / {2} SLOTS";

        [Header("Slots")]
        [SerializeField] private ScrollRect _slotsScroll;
        [SerializeField] private Transform _slotsRoot;
        [SerializeField] private Transform _slotsInactiveRoot;
        [SerializeField] private ShowcaseSlotView _slotPrefab;

        [Header("Bank")]
        [SerializeField] private TMP_Text _incomeText;
        [SerializeField] private TMP_Text _bankText;
        [SerializeField] private TMP_Text _bankCapacityText;
        [SerializeField] private TMP_Text _bankHintText;
        [SerializeField] private RectTransform _bankFill;
        [SerializeField] private Button _bankUpgradeButton;
        [SerializeField] private Button _collectButton;
        [SerializeField] private MoneyBurst _moneyBurst;
        [SerializeField] private int _collectBurstCount = 12;
        [SerializeField] private string _bankCapacityFormat = "/ {0}";
        [SerializeField] private string _bankFullInHoursFormat = "FULL IN {0} H {1} MIN";
        [SerializeField] private string _bankFullInMinutesFormat = "FULL IN {0} MIN";
        [SerializeField] private string _bankFullText = "FULL";

        [Header("Popups")]
        [SerializeField] private ShowcasePickerPopup _pickerPopup;
        [SerializeField] private ShowcaseBankPopup _bankPopup;

        private readonly List<ShowcaseSlotView> _slots = new List<ShowcaseSlotView>();
        private ComponentPool<ShowcaseSlotView> _slotsPool;

        private ComponentPool<ShowcaseSlotView> SlotsPool => _slotsPool ??= new ComponentPool<ShowcaseSlotView>(_slotPrefab, _slotsInactiveRoot);

        private void OnEnable()
        {
            _bankUpgradeButton.onClick.AddListener(BankUpgradeButtonClickHandle);
            _collectButton.onClick.AddListener(CollectButtonClickHandle);
            _pickerPopup.CloseClicked += PickerCloseClickHandle;
            _pickerPopup.ConfirmClicked += PickerConfirmClickHandle;
            _pickerPopup.RemoveClicked += PickerRemoveClickHandle;
            _bankPopup.CloseClicked += BankCloseClickHandle;
            _bankPopup.UpgradeClicked += BankUpgradeClickHandle;
        }

        public void PrewarmSlots(int count)
        {
            SlotsPool.Prewarm(count);
        }

        public void SetSlotsCount(int count)
        {
            while (_slots.Count > count)
            {
                var last = _slots[_slots.Count - 1];
                last.Clicked -= SlotClickHandle;
                last.Clear();
                SlotsPool.Release(last);
                _slots.RemoveAt(_slots.Count - 1);
            }

            while (_slots.Count < count)
            {
                var slot = SlotsPool.Get(_slotsRoot);
                slot.transform.SetAsLastSibling();
                slot.SetIndex(_slots.Count);
                slot.Clicked += SlotClickHandle;
                _slots.Add(slot);
            }
        }

        public void SetSlotsCountText(int filledCount, int openedCount, int maxCount)
        {
            _slotsCountText.text = string.Format(_slotsCountFormat, filledCount, openedCount, maxCount);
        }

        public void SetSlotSkin(int index, SkinCardData data)
        {
            _slots[index].SetSkin(data);
        }

        public void SetSlotIncome(int index, float incomePerHour)
        {
            _slots[index].SetIncome(incomePerHour);
        }

        public void SetSlotEmpty(int index)
        {
            _slots[index].SetEmpty();
        }

        public void SetSlotBuy(int index, int maxSlotsCount, float price, bool canBuy)
        {
            _slots[index].SetBuy(index + 1, maxSlotsCount, price, canBuy);
        }

        public void ResetScroll()
        {
            _slotsScroll.verticalNormalizedPosition = 1f;
        }

        public void SetBank(float incomePerHour, float bank, float capacity, TimeSpan timeToFull, bool canUpgradeBank)
        {
            _incomeText.text = NumberCounterFormatter.FormatMoney(incomePerHour);
            _bankText.text = NumberCounterFormatter.FormatMoney(bank);
            _bankCapacityText.text = string.Format(_bankCapacityFormat, NumberCounterFormatter.FormatMoney(capacity));

            var fill = capacity > 0f ? Mathf.Clamp01(bank / capacity) : 0f;
            _bankFill.anchorMax = new Vector2(fill, 1f);

            _bankUpgradeButton.gameObject.SetActive(canUpgradeBank);
            _collectButton.interactable = bank > 0f;
            _bankHintText.text = FormatTimeToFull(bank, capacity, incomePerHour, timeToFull);
        }

        public void PlayCollect()
        {
            _moneyBurst.PlayAt((RectTransform)_collectButton.transform, _collectBurstCount);
        }

        public void ShowPickerFilled(int slotNumber, SkinCardData data, float incomePerHour)
        {
            _pickerPopup.ShowFilled(slotNumber, data, incomePerHour);
        }

        public void ShowPickerEmpty(int slotNumber)
        {
            _pickerPopup.ShowEmpty(slotNumber);
        }

        public void SetPickerChoice(bool hasChoice, float currentIncomePerHour, float newIncomePerHour)
        {
            _pickerPopup.SetChoice(hasChoice, currentIncomePerHour, newIncomePerHour);
        }

        public void HidePicker()
        {
            _pickerPopup.Hide();
        }

        public void ShowBankPopup()
        {
            _bankPopup.Show();
        }

        public void SetBankLevel(int index, float capacity, float capacityGain, float upgradeCost, ShowcaseBankLevelState state, bool canBuy)
        {
            _bankPopup.SetLevel(index, capacity, capacityGain, upgradeCost, state, canBuy);
        }

        public void SetBankLevelsCount(int count)
        {
            _bankPopup.SetLevelsCount(count);
        }

        public void HideBankPopup()
        {
            _bankPopup.Hide();
        }

        public void ClearSlots()
        {
            SetSlotsCount(0);
        }

        private string FormatTimeToFull(float bank, float capacity, float incomePerHour, TimeSpan timeToFull)
        {
            if (capacity > 0f && bank >= capacity)
            {
                return _bankFullText;
            }

            if (incomePerHour <= 0f)
            {
                return string.Empty;
            }

            var totalMinutes = (int)Math.Ceiling(timeToFull.TotalMinutes);
            var hours = totalMinutes / 60;
            var minutes = totalMinutes % 60;

            return hours > 0
                ? string.Format(_bankFullInHoursFormat, hours, minutes)
                : string.Format(_bankFullInMinutesFormat, minutes);
        }

        private void SlotClickHandle(ShowcaseSlotView slot)
        {
            SlotClicked?.Invoke(slot.Index);
        }

        private void BankUpgradeButtonClickHandle()
        {
            BankOpenClicked?.Invoke();
        }

        private void CollectButtonClickHandle()
        {
            CollectClicked?.Invoke();
        }

        private void PickerCloseClickHandle()
        {
            PickerCloseClicked?.Invoke();
        }

        private void PickerConfirmClickHandle()
        {
            PickerConfirmClicked?.Invoke();
        }

        private void PickerRemoveClickHandle()
        {
            PickerRemoveClicked?.Invoke();
        }

        private void BankCloseClickHandle()
        {
            BankCloseClicked?.Invoke();
        }

        private void BankUpgradeClickHandle()
        {
            BankUpgradeClicked?.Invoke();
        }

        private void OnDisable()
        {
            _bankUpgradeButton.onClick.RemoveListener(BankUpgradeButtonClickHandle);
            _collectButton.onClick.RemoveListener(CollectButtonClickHandle);
            _pickerPopup.CloseClicked -= PickerCloseClickHandle;
            _pickerPopup.ConfirmClicked -= PickerConfirmClickHandle;
            _pickerPopup.RemoveClicked -= PickerRemoveClickHandle;
            _bankPopup.CloseClicked -= BankCloseClickHandle;
            _bankPopup.UpgradeClicked -= BankUpgradeClickHandle;
        }
    }
}
