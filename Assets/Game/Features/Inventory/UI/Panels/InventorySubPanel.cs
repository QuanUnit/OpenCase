using System;
using Shared.UI;
using Shared.UI.SelectableSet;
using QCore.UISystem.Panels;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Inventory.UI.Panels
{
    public class InventorySubPanel : Panel
    {
        public event Action SellClicked;
        public event Action StartSelectingClicked;
        public event Action StopSelectingClicked;
        public event Action SelectAllClicked;
        public event Action DeselectAllClicked;

        public SkinDetailsPopup SkinDetailsPopup => _skinDetailsPopup;
        public SkinPicker SkinPicker => _skinPicker;

        [SerializeField] private SkinPicker _skinPicker;
        [SerializeField] private SelectableSetControlBlock _selectableSetControlBlock;
        [SerializeField] private SkinDetailsPopup _skinDetailsPopup;
        [SerializeField] private Button _sellButton;
        [SerializeField] private TextedCurrencyView _sellButtonCurrency;
        [SerializeField] private TMP_Text _itemsCount;
        [SerializeField] private TextedCurrencyView _totalValue;

        private void OnEnable()
        {
            _sellButton.onClick.AddListener(SellClickHandle);
            _selectableSetControlBlock.StartSelectingButton.onClick.AddListener(StartSelectingClickHandle);
            _selectableSetControlBlock.StopSelectingButton.onClick.AddListener(StopSelectingClickHandle);
            _selectableSetControlBlock.SelectAllButton.onClick.AddListener(SelectAllClickHandle);
            _selectableSetControlBlock.DeselectAllButton.onClick.AddListener(DeselectAllClickHandle);
        }

        public void SetSelectingMode(bool isSelecting)
        {
            _selectableSetControlBlock.StartSelectingButton.gameObject.SetActive(isSelecting == false);
            _selectableSetControlBlock.StopSelectingButton.gameObject.SetActive(isSelecting);
            _selectableSetControlBlock.SelectAllButton.gameObject.SetActive(isSelecting);
            _selectableSetControlBlock.DeselectAllButton.gameObject.SetActive(isSelecting);
            _sellButton.gameObject.SetActive(isSelecting);
        }

        public void SetSellButtonPrice(float price)
        {
            _sellButtonCurrency.SetView(price);
        }

        public void SetSummary(int count, float totalValue)
        {
            _itemsCount.SetText("{0}", count);
            _totalValue.SetView(totalValue);
        }

        private void SellClickHandle()
        {
            SellClicked?.Invoke();
        }

        private void StartSelectingClickHandle()
        {
            StartSelectingClicked?.Invoke();
        }

        private void StopSelectingClickHandle()
        {
            StopSelectingClicked?.Invoke();
        }

        private void SelectAllClickHandle()
        {
            SelectAllClicked?.Invoke();
        }

        private void DeselectAllClickHandle()
        {
            DeselectAllClicked?.Invoke();
        }

        private void OnDisable()
        {
            _sellButton.onClick.RemoveListener(SellClickHandle);
            _selectableSetControlBlock.StartSelectingButton.onClick.RemoveListener(StartSelectingClickHandle);
            _selectableSetControlBlock.StopSelectingButton.onClick.RemoveListener(StopSelectingClickHandle);
            _selectableSetControlBlock.SelectAllButton.onClick.RemoveListener(SelectAllClickHandle);
            _selectableSetControlBlock.DeselectAllButton.onClick.RemoveListener(DeselectAllClickHandle);
        }
    }
}
