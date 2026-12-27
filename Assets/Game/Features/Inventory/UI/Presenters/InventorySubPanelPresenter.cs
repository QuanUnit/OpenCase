using System.Linq;
using Features.Inventory.Data;
using Features.Inventory.Services;
using Features.Inventory.UI.Panels;
using Features.Skins.Data;
using QCore.UISystem.Presenters;
using QCore.UISystem.Services;

namespace Features.Inventory.UI.Presenters
{
    public class InventorySubPanelPresenter : PanelPresenter<InventorySubPanel>
    {
        private readonly IInventoryService _inventoryService;
        private readonly IUIPanelsService _uiPanelsService;
        private readonly ISkinSellService _skinSellService;
        private readonly ISkinCardDataFactory _skinCardDataFactory;
        private readonly ISkinLockService _skinLockService;

        private readonly SelectedSkinsBuffer _selectedSkinsBuffer = new SelectedSkinsBuffer();

        private SkinPickerController _skinPicker;
        private bool _isSelecting;

        public InventorySubPanelPresenter(IInventoryService inventoryService, IUIPanelsService uiPanelsService, ISkinSellService skinSellService, ISkinCardDataFactory skinCardDataFactory, ISkinLockService skinLockService)
        {
            _inventoryService = inventoryService;
            _uiPanelsService = uiPanelsService;
            _skinSellService = skinSellService;
            _skinCardDataFactory = skinCardDataFactory;
            _skinLockService = skinLockService;
        }

        protected override void StartPresentingInternal()
        {
            _skinPicker = new SkinPickerController(Panel.SkinPicker, _skinCardDataFactory);
            _skinPicker.SkinClicked += SkinClickHandle;
            _skinPicker.Start(GetCardState);
            _skinPicker.Model.Changed += PickerModelChangeHandle;

            Panel.SellClicked += SellClickHandle;
            Panel.StartSelectingClicked += StartSelectingClickHandle;
            Panel.StopSelectingClicked += StopSelectingClickHandle;
            Panel.SelectAllClicked += SelectAllClickHandle;
            Panel.DeselectAllClicked += DeselectAllClickHandle;

            _inventoryService.Changed += InventoryChangeHandle;
            _skinLockService.Changed += SkinLockChangeHandle;

            SetSelecting(false);
            RefreshSkins();
        }

        private SkinCardState GetCardState(Skin skin)
        {
            if (_skinLockService.IsLocked(skin.Id) == true)
            {
                return SkinCardState.Unavailable;
            }

            return _selectedSkinsBuffer.Contains(skin) == true ? SkinCardState.Selected : SkinCardState.Normal;
        }

        private void SkinClickHandle(Skin skin)
        {
            if (_isSelecting == false)
            {
                _uiPanelsService.OpenWithPayload(() => Panel.SkinDetailsPopup, skin.Id);
                return;
            }

            if (_skinLockService.IsLocked(skin.Id) == true)
            {
                return;
            }

            if (_selectedSkinsBuffer.Contains(skin) == true)
            {
                _selectedSkinsBuffer.RemoveSelected(skin);
            }
            else
            {
                _selectedSkinsBuffer.AddSelected(skin);
            }

            RefreshSelection();
        }

        private void StartSelectingClickHandle()
        {
            SetSelecting(true);
        }

        private void StopSelectingClickHandle()
        {
            SetSelecting(false);
        }

        private void SelectAllClickHandle()
        {
            foreach (var entry in _skinPicker.Model.Filtered)
            {
                if (_skinLockService.IsLocked(entry.Skin.Id) == true)
                {
                    continue;
                }

                _selectedSkinsBuffer.AddSelected(entry.Skin);
            }

            RefreshSelection();
        }

        private void DeselectAllClickHandle()
        {
            _selectedSkinsBuffer.Clear();

            RefreshSelection();
        }

        private void SellClickHandle()
        {
            var skins = _selectedSkinsBuffer.Skins.ToList();

            SetSelecting(false);

            _skinSellService.SellAll(skins);
        }

        private void SetSelecting(bool isSelecting)
        {
            _isSelecting = isSelecting;
            _selectedSkinsBuffer.Clear();

            Panel.SetSelectingMode(isSelecting);
            RefreshSelection();
        }

        private void RefreshSelection()
        {
            Panel.SetSellButtonPrice(_skinSellService.GetSellPrice(_selectedSkinsBuffer.Skins.ToList()).ToUnits());
            _skinPicker.RefreshStates();
            RefreshAllSelected();
        }

        private void RefreshAllSelected()
        {
            var selectableSkins = _skinPicker.Model.Filtered
                .Select(entry => entry.Skin)
                .Where(skin => _skinLockService.IsLocked(skin.Id) == false);

            Panel.SetAllSelected(_selectedSkinsBuffer.ContainsAll(selectableSkins));
        }

        private void PickerModelChangeHandle()
        {
            RefreshAllSelected();
        }

        private void InventoryChangeHandle(InventoryChange change)
        {
            foreach (var skin in change.Removed)
            {
                _selectedSkinsBuffer.RemoveSelected(skin);
            }

            RefreshSkins();
            Panel.SetSellButtonPrice(_skinSellService.GetSellPrice(_selectedSkinsBuffer.Skins.ToList()).ToUnits());
        }

        private void SkinLockChangeHandle()
        {
            var lockedSkins = _selectedSkinsBuffer.Skins
                .Where(skin => _skinLockService.IsLocked(skin.Id) == true)
                .ToList();

            foreach (var skin in lockedSkins)
            {
                _selectedSkinsBuffer.RemoveSelected(skin);
            }

            RefreshSelection();
        }

        private void RefreshSkins()
        {
            var skins = _inventoryService.AllSkins.ToList();

            _skinPicker.SetSkins(skins);
            Panel.SetSummary(skins.Count, _skinSellService.GetSellPrice(skins).ToUnits());
        }

        protected override void StopPresentingInternal()
        {
            _skinPicker.SkinClicked -= SkinClickHandle;
            _skinPicker.Model.Changed -= PickerModelChangeHandle;
            _skinPicker.Stop();

            Panel.SellClicked -= SellClickHandle;
            Panel.StartSelectingClicked -= StartSelectingClickHandle;
            Panel.StopSelectingClicked -= StopSelectingClickHandle;
            Panel.SelectAllClicked -= SelectAllClickHandle;
            Panel.DeselectAllClicked -= DeselectAllClickHandle;

            _inventoryService.Changed -= InventoryChangeHandle;
            _skinLockService.Changed -= SkinLockChangeHandle;

            _uiPanelsService.Close<SkinDetailsPopup>();
            _selectedSkinsBuffer.Clear();
        }
    }
}
