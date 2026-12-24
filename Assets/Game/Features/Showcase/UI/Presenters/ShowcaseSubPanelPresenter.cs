using System;
using System.Collections.Generic;
using System.Linq;
using Features.Inventory.Data;
using Features.Inventory.Services;
using Features.Inventory.UI.Panels;
using Features.Inventory.UI.Presenters;
using Features.Showcase.Configs;
using Features.Showcase.Data;
using Features.Showcase.Services;
using Features.Showcase.UI.Panels;
using Features.Skins.Data;
using Features.Wallet.Services;
using QCore.UISystem.Presenters;
using Shared.Economy;

namespace Features.Showcase.UI.Presenters
{
    public class ShowcaseSubPanelPresenter : PanelPresenter<ShowcaseSubPanel>
    {
        private const int NoSlot = -1;

        private readonly IShowcaseService _showcaseService;
        private readonly ShowcaseConfig _config;
        private readonly IInventoryService _inventoryService;
        private readonly ISkinLockService _skinLockService;
        private readonly ISkinCardDataFactory _skinCardDataFactory;
        private readonly IWallet<Money> _wallet;
        private readonly List<Skin> _shownSkins = new List<Skin>();

        private int _pickerSlotIndex = NoSlot;
        private Skin _pickedSkin;
        private SkinPickerController _skinPicker;

        public ShowcaseSubPanelPresenter(IShowcaseService showcaseService, ShowcaseConfig config, IInventoryService inventoryService, ISkinLockService skinLockService, ISkinCardDataFactory skinCardDataFactory, IWallet<Money> wallet)
        {
            _showcaseService = showcaseService;
            _config = config;
            _inventoryService = inventoryService;
            _skinLockService = skinLockService;
            _skinCardDataFactory = skinCardDataFactory;
            _wallet = wallet;
        }

        protected override void StartPresentingInternal()
        {
            _pickerSlotIndex = NoSlot;
            _pickedSkin = null;
            _shownSkins.Clear();

            _skinPicker = new SkinPickerController(Panel.SkinPicker, _skinCardDataFactory);
            _skinPicker.SetCardDataGetter(CreatePickerCardData);
            _skinPicker.SetEntryGetter(CreatePickerEntry);
            _skinPicker.SkinClicked += PickerSkinClickHandle;
            _skinPicker.Start(GetPickerCardState);
            _skinPicker.Model.SetSort(SkinPickerSortField.Price, true);

            Panel.SlotClicked += SlotClickHandle;
            Panel.CollectClicked += CollectClickHandle;
            Panel.BankOpenClicked += BankOpenClickHandle;
            Panel.BankCloseClicked += BankCloseClickHandle;
            Panel.BankUpgradeClicked += BankUpgradeClickHandle;
            Panel.PickerCloseClicked += PickerCloseClickHandle;
            Panel.PickerConfirmClicked += PickerConfirmClickHandle;
            Panel.PickerRemoveClicked += PickerRemoveClickHandle;

            _showcaseService.SlotsChanged += SlotsChangeHandle;
            _showcaseService.BankChanged += BankChangeHandle;
            _inventoryService.Changed += InventoryChangeHandle;
            _skinLockService.Changed += SkinLockChangeHandle;
            _wallet.Changed += WalletChangeHandle;

            Panel.HidePicker();
            Panel.HideBankPopup();
            Panel.PrewarmSlots(_showcaseService.MaxSlotsCount);
            Panel.ResetScroll();

            RefreshSlots();
            RefreshBank();
        }

        private SkinPickerEntry CreatePickerEntry(Skin skin)
        {
            var entry = _skinCardDataFactory.CreateEntry(skin);

            return new SkinPickerEntry(skin, entry.Rarity, _showcaseService.GetIncomePerHour(skin));
        }

        private SkinCardData CreatePickerCardData(Skin skin)
        {
            return _skinCardDataFactory.Create(skin).WithPrice(_showcaseService.GetIncomePerHour(skin), _config.PickerIncomeFormat);
        }

        private SkinCardState GetPickerCardState(Skin skin)
        {
            return _pickedSkin != null && _pickedSkin.Id == skin.Id ? SkinCardState.Selected : SkinCardState.Normal;
        }

        private void RefreshSlots()
        {
            var slots = _showcaseService.Slots;
            var hasBuySlot = _showcaseService.TryGetNextSlotPrice(out _);
            var viewsCount = hasBuySlot == true ? slots.Count + 1 : slots.Count;

            Panel.SetSlotsCount(viewsCount);

            while (_shownSkins.Count > slots.Count)
            {
                _shownSkins.RemoveAt(_shownSkins.Count - 1);
            }

            while (_shownSkins.Count < slots.Count)
            {
                _shownSkins.Add(null);
            }

            var filledCount = 0;

            for (var index = 0; index < slots.Count; index++)
            {
                if (_showcaseService.TryGetSkin(index, out var skin) == true)
                {
                    filledCount++;
                    RefreshFilledSlot(index, skin);
                    continue;
                }

                _shownSkins[index] = null;
                Panel.SetSlotEmpty(index);
            }

            RefreshBuySlot();

            Panel.SetSlotsCountText(filledCount, slots.Count, _showcaseService.MaxSlotsCount);
        }

        private void RefreshFilledSlot(int index, Skin skin)
        {
            if (_shownSkins[index] == null || _shownSkins[index].Id != skin.Id)
            {
                _shownSkins[index] = skin;
                Panel.SetSlotSkin(index, _skinCardDataFactory.Create(skin));
            }

            Panel.SetSlotIncome(index, _showcaseService.GetSlotIncomePerHour(index).ToUnits());
        }

        private void RefreshBuySlot()
        {
            if (_showcaseService.TryGetNextSlotPrice(out var price) == false)
            {
                return;
            }

            Panel.SetSlotBuy(_showcaseService.Slots.Count, _showcaseService.MaxSlotsCount, price.ToUnits(), _wallet.IsEnoughForSpend(price));
        }

        private void RefreshBank()
        {
            var bank = _showcaseService.Bank;
            var capacity = _showcaseService.BankCapacity;
            var incomePerHour = _showcaseService.IncomePerHour;
            var timeToFull = TimeSpan.Zero;

            if (incomePerHour.IsPositive == true && bank < capacity)
            {
                timeToFull = TimeSpan.FromHours((double)(capacity - bank).Cents / incomePerHour.Cents);
            }

            Panel.SetBank(incomePerHour.ToUnits(), bank.ToUnits(), capacity.ToUnits(), timeToFull, _showcaseService.TryGetNextBankLevel(out _));

            if (Panel.IsBankPopupShown == true)
            {
                RefreshBankLevels();
            }
        }

        private void RefreshBankLevels()
        {
            var levels = _config.BankLevels;
            var currentLevel = _showcaseService.BankLevel;

            Panel.SetBankLevelsCount(levels.Count);

            for (var index = 0; index < levels.Count; index++)
            {
                var level = levels[index];
                var previousCapacity = index > 0 ? levels[index - 1].Capacity : default(Money);
                var capacityGain = level.Capacity - previousCapacity;
                var levelNumber = index + 1;
                var state = levelNumber <= currentLevel
                    ? ShowcaseBankLevelState.Owned
                    : levelNumber == currentLevel + 1 ? ShowcaseBankLevelState.Next : ShowcaseBankLevelState.Locked;

                Panel.SetBankLevel(index, level.Capacity.ToUnits(), capacityGain.ToUnits(), level.UpgradeCost.ToUnits(), state, _wallet.IsEnoughForSpend(level.UpgradeCost));
            }
        }

        private void SlotClickHandle(int index)
        {
            if (index >= _showcaseService.Slots.Count)
            {
                _showcaseService.TryBuySlot();
                return;
            }

            OpenPicker(index);
        }

        private void OpenPicker(int index)
        {
            _pickerSlotIndex = index;
            _pickedSkin = null;

            if (_showcaseService.TryGetSkin(index, out var skin) == true)
            {
                Panel.ShowPickerFilled(index + 1, _skinCardDataFactory.Create(skin), _showcaseService.GetSlotIncomePerHour(index).ToUnits());
            }
            else
            {
                Panel.ShowPickerEmpty(index + 1);
            }

            RefreshPickerSkins();
            RefreshPickerChoice();
        }

        private void RefreshPickerSkins()
        {
            var skins = _inventoryService.AllSkins.Where(skin => _skinLockService.IsLocked(skin.Id) == false).ToList();

            if (_pickedSkin != null && skins.Contains(_pickedSkin) == false)
            {
                _pickedSkin = null;
                RefreshPickerChoice();
            }

            _skinPicker.SetSkins(skins);
        }

        private void RefreshPickerChoice()
        {
            var currentIncome = _showcaseService.GetSlotIncomePerHour(_pickerSlotIndex).ToUnits();
            var newIncome = _pickedSkin == null ? 0f : _showcaseService.GetIncomePerHour(_pickedSkin).ToUnits();

            Panel.SetPickerChoice(_pickedSkin != null, currentIncome, newIncome);
        }

        private void ClosePicker()
        {
            _pickerSlotIndex = NoSlot;
            _pickedSkin = null;
            Panel.HidePicker();
        }

        private void PickerSkinClickHandle(Skin skin)
        {
            _pickedSkin = _pickedSkin != null && _pickedSkin.Id == skin.Id ? null : skin;

            _skinPicker.RefreshStates();
            RefreshPickerChoice();
        }

        private void PickerConfirmClickHandle()
        {
            var slotIndex = _pickerSlotIndex;
            var skin = _pickedSkin;

            if (skin == null)
            {
                return;
            }

            ClosePicker();
            _showcaseService.Place(slotIndex, skin);
        }

        private void PickerRemoveClickHandle()
        {
            var slotIndex = _pickerSlotIndex;

            ClosePicker();
            _showcaseService.Remove(slotIndex);
        }

        private void PickerCloseClickHandle()
        {
            ClosePicker();
        }

        private void BankOpenClickHandle()
        {
            Panel.ShowBankPopup();
            RefreshBankLevels();
        }

        private void BankCloseClickHandle()
        {
            Panel.HideBankPopup();
        }

        private void BankUpgradeClickHandle()
        {
            _showcaseService.TryUpgradeBank();
        }

        private void CollectClickHandle()
        {
            var collected = _showcaseService.Collect();

            if (collected.IsPositive == true)
            {
                Panel.PlayCollect();
            }
        }

        private void SlotsChangeHandle()
        {
            RefreshSlots();
            RefreshBank();
        }

        private void BankChangeHandle()
        {
            RefreshBank();
        }

        private void InventoryChangeHandle(InventoryChange change)
        {
            RefreshSlots();

            if (Panel.IsPickerShown == true)
            {
                RefreshPickerSkins();
            }
        }

        private void SkinLockChangeHandle()
        {
            if (Panel.IsPickerShown == true)
            {
                RefreshPickerSkins();
            }
        }

        private void WalletChangeHandle(IWallet<Money> sender, Money delta, Money current)
        {
            RefreshBuySlot();

            if (Panel.IsBankPopupShown == true)
            {
                RefreshBankLevels();
            }
        }

        protected override void StopPresentingInternal()
        {
            _skinPicker.SkinClicked -= PickerSkinClickHandle;
            _skinPicker.Stop();

            Panel.SlotClicked -= SlotClickHandle;
            Panel.CollectClicked -= CollectClickHandle;
            Panel.BankOpenClicked -= BankOpenClickHandle;
            Panel.BankCloseClicked -= BankCloseClickHandle;
            Panel.BankUpgradeClicked -= BankUpgradeClickHandle;
            Panel.PickerCloseClicked -= PickerCloseClickHandle;
            Panel.PickerConfirmClicked -= PickerConfirmClickHandle;
            Panel.PickerRemoveClicked -= PickerRemoveClickHandle;

            _showcaseService.SlotsChanged -= SlotsChangeHandle;
            _showcaseService.BankChanged -= BankChangeHandle;
            _inventoryService.Changed -= InventoryChangeHandle;
            _skinLockService.Changed -= SkinLockChangeHandle;
            _wallet.Changed -= WalletChangeHandle;

            Panel.HidePicker();
            Panel.HideBankPopup();
            Panel.ClearSlots();
            _shownSkins.Clear();
        }
    }
}
