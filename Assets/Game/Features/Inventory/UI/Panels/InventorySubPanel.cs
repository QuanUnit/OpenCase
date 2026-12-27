using System;
using Shared.UI;
using Shared.UI.Layout.Orientation;
using Shared.UI.SelectableSet;
using QCore.UISystem.Panels;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Inventory.UI.Panels
{
    public class InventorySubPanel : Panel, IOrientationRefreshable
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
        [SerializeField] private GameObject _selectionControlsRoot;

        private bool _isPortrait;
        private bool _isSelecting;
        private bool _isAllSelected;

        private void OnEnable()
        {
            var orientationRoot = GetComponentInParent<OrientationRoot>(true);

            if (orientationRoot != null)
            {
                _isPortrait = orientationRoot.Current == LayoutOrientation.Portrait;
                RefreshSelectionControls();
            }

            _sellButton.onClick.AddListener(SellClickHandle);
            _selectableSetControlBlock.StartSelectingButton.onClick.AddListener(StartSelectingClickHandle);
            _selectableSetControlBlock.StopSelectingButton.onClick.AddListener(StopSelectingClickHandle);
            _selectableSetControlBlock.SelectAllButton.onClick.AddListener(SelectAllClickHandle);
            _selectableSetControlBlock.DeselectAllButton.onClick.AddListener(DeselectAllClickHandle);
        }

        public void SetSelectingMode(bool isSelecting)
        {
            _isSelecting = isSelecting;

            RefreshSelectionControls();
        }

        public void SetAllSelected(bool isAllSelected)
        {
            _isAllSelected = isAllSelected;

            RefreshSelectionControls();
        }

        public void RefreshLayout(LayoutOrientation orientation, bool isOrientationChanged)
        {
            _isPortrait = orientation == LayoutOrientation.Portrait;

            RefreshSelectionControls();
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

        private void RefreshSelectionControls()
        {
            var isSelectAllShown = _isSelecting == true && (_isPortrait == false || _isAllSelected == false);
            var isDeselectAllShown = _isSelecting == true && (_isPortrait == false || _isAllSelected == true);

            _selectionControlsRoot.SetActive(_isPortrait == false || _isSelecting == true);
            _selectableSetControlBlock.StartSelectingButton.gameObject.SetActive(_isSelecting == false);
            _selectableSetControlBlock.StopSelectingButton.gameObject.SetActive(_isSelecting);
            _selectableSetControlBlock.SelectAllButton.gameObject.SetActive(isSelectAllShown);
            _selectableSetControlBlock.DeselectAllButton.gameObject.SetActive(isDeselectAllShown);
            _sellButton.gameObject.SetActive(_isSelecting);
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
