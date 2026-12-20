using System;
using Features.Inventory.UI.Panels;
using Features.Skins.Data;
using Shared.UI.Effects;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Showcase.UI.Panels
{
    public class ShowcasePickerPopup : MonoBehaviour
    {
        public event Action CloseClicked;
        public event Action ConfirmClicked;
        public event Action RemoveClicked;

        public SkinPicker SkinPicker => _skinPicker;
        public bool IsShown => gameObject.activeSelf;

        [SerializeField] private SkinPicker _skinPicker;
        [SerializeField] private TMP_Text _titleText;
        [SerializeField] private TMP_Text _slotText;
        [SerializeField] private ShowcaseSlotView _slotView;
        [SerializeField] private TMP_Text _incomeText;
        [SerializeField] private Button _confirmButton;
        [SerializeField] private TMP_Text _confirmButtonText;
        [SerializeField] private Button _removeButton;
        [SerializeField] private Button _closeButton;
        [SerializeField] private string _swapTitleText = "SWAP SKIN";
        [SerializeField] private string _placeTitleText = "PLACE A SKIN";
        [SerializeField] private string _filledSlotFormat = "SLOT {0} · IN IT NOW";
        [SerializeField] private string _emptySlotFormat = "SLOT {0} · EMPTY";
        [SerializeField] private string _swapButtonText = "SWAP";
        [SerializeField] private string _placeButtonText = "PLACE";
        [SerializeField] private string _incomeChangeFormat = "+{0} → +{1} / h";
        [SerializeField] private string _noChoiceText = "Tap a skin to compare";

        private void OnEnable()
        {
            _closeButton.onClick.AddListener(CloseButtonClickHandle);
            _confirmButton.onClick.AddListener(ConfirmButtonClickHandle);
            _removeButton.onClick.AddListener(RemoveButtonClickHandle);
        }

        public void ShowFilled(int slotNumber, SkinCardData data, float incomePerHour)
        {
            _titleText.text = _swapTitleText;
            _slotText.text = string.Format(_filledSlotFormat, slotNumber);
            _confirmButtonText.text = _swapButtonText;
            _removeButton.gameObject.SetActive(true);

            gameObject.SetActive(true);

            _slotView.SetClickable(false);
            _slotView.SetSkin(data);
            _slotView.SetIncome(incomePerHour);
        }

        public void ShowEmpty(int slotNumber)
        {
            _titleText.text = _placeTitleText;
            _slotText.text = string.Format(_emptySlotFormat, slotNumber);
            _confirmButtonText.text = _placeButtonText;
            _removeButton.gameObject.SetActive(false);

            gameObject.SetActive(true);

            _slotView.SetClickable(false);
            _slotView.SetEmpty();
        }

        public void SetChoice(bool hasChoice, float currentIncomePerHour, float newIncomePerHour)
        {
            _confirmButton.interactable = hasChoice;
            _incomeText.text = hasChoice == true
                ? string.Format(_incomeChangeFormat, NumberCounterFormatter.FormatMoney(currentIncomePerHour), NumberCounterFormatter.FormatMoney(newIncomePerHour))
                : _noChoiceText;
        }

        public void Hide()
        {
            _skinPicker.CloseDropdowns();
            _slotView.Clear();
            gameObject.SetActive(false);
        }

        private void CloseButtonClickHandle()
        {
            CloseClicked?.Invoke();
        }

        private void ConfirmButtonClickHandle()
        {
            ConfirmClicked?.Invoke();
        }

        private void RemoveButtonClickHandle()
        {
            RemoveClicked?.Invoke();
        }

        private void OnDisable()
        {
            _closeButton.onClick.RemoveListener(CloseButtonClickHandle);
            _confirmButton.onClick.RemoveListener(ConfirmButtonClickHandle);
            _removeButton.onClick.RemoveListener(RemoveButtonClickHandle);
        }
    }
}
