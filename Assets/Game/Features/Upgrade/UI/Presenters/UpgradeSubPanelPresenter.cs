using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Features.Inventory.Data;
using Features.Inventory.Services;
using Features.Inventory.UI.Panels;
using Features.Inventory.UI.Presenters;
using Features.Skins.Data;
using Features.Skins.Services;
using Features.Upgrade.Configs;
using Features.Upgrade.Data;
using Features.Upgrade.Services;
using Features.Upgrade.UI.Panels;
using Features.Wallet.Services;
using QCore.UISystem.Presenters;
using Shared.Economy;
using UnityEngine;

namespace Features.Upgrade.UI.Presenters
{
    public class UpgradeSubPanelPresenter : PanelPresenter<UpgradeSubPanel>
    {
        private const int NoSelection = -1;

        private readonly IUpgradeService _upgradeService;
        private readonly IInventoryService _inventoryService;
        private readonly ISkinsDatabaseService _skinsDatabaseService;
        private readonly ISkinsUIContextDataService _skinsUIContextDataService;
        private readonly IWallet<Money> _wallet;
        private readonly UpgradeConfig _upgradeConfig;
        private readonly ISkinCardDataFactory _skinCardDataFactory;
        private readonly List<Skin> _sources = new List<Skin>();
        private readonly List<Skin> _targets = new List<Skin>();
        private readonly List<float> _chances = new List<float>();
        private readonly List<UpgradeTargetOption.Data> _targetsData = new List<UpgradeTargetOption.Data>();

        private bool[] _multipliersAvailability;
        private int _multiplierIndex = NoSelection;
        private int _targetIndex = NoSelection;
        private Money _extra;
        private bool _isRolling;
        private CancellationTokenSource _rollCancellation;
        private SkinPickerController _skinPicker;

        public UpgradeSubPanelPresenter(IUpgradeService upgradeService, IInventoryService inventoryService, ISkinsDatabaseService skinsDatabaseService, ISkinsUIContextDataService skinsUIContextDataService, IWallet<Money> wallet, UpgradeConfig upgradeConfig, ISkinCardDataFactory skinCardDataFactory)
        {
            _upgradeService = upgradeService;
            _inventoryService = inventoryService;
            _skinsDatabaseService = skinsDatabaseService;
            _skinsUIContextDataService = skinsUIContextDataService;
            _wallet = wallet;
            _upgradeConfig = upgradeConfig;
            _skinCardDataFactory = skinCardDataFactory;
        }

        protected override void StartPresentingInternal()
        {
            _multipliersAvailability = new bool[_upgradeService.Multipliers.Count];
            _rollCancellation = new CancellationTokenSource();

            _skinPicker = new SkinPickerController(Panel.SkinPicker, _skinCardDataFactory);
            _skinPicker.SkinClicked += SkinClickHandle;
            _skinPicker.Start(GetCardState);

            Panel.MultiplierClicked += MultiplierClickHandle;
            Panel.UpgradeClicked += UpgradeClickHandle;
            Panel.TargetClicked += TargetClickHandle;
            Panel.RefreshTargetsClicked += RefreshTargetsClickHandle;
            Panel.ExtraChanged += ExtraChangeHandle;

            _inventoryService.Changed += InventoryChangeHandle;
            _wallet.Changed += WalletChangeHandle;

            Panel.SetMultipliers(_upgradeService.Multipliers);
            RefreshSkins();
            Panel.SetInputBlocked(false);
            Panel.ResetResult();

            ClearSelection();
        }

        private SkinCardState GetCardState(Skin skin)
        {
            var isSelected = _sources.Exists(source => source.Id == skin.Id);

            return isSelected == true ? SkinCardState.Selected : SkinCardState.Normal;
        }

        private void SkinClickHandle(Skin skin)
        {
            var selectedIndex = _sources.FindIndex(source => source.Id == skin.Id);
            var isSelecting = selectedIndex == NoSelection;

            if (isSelecting == true)
            {
                _sources.Add(skin);
            }
            else
            {
                _sources.RemoveAt(selectedIndex);
            }

            Panel.ResetResult();
            _skinPicker.RefreshStates();

            RefreshSources();
        }

        private void RefreshSources()
        {
            if (_sources.Count == 0)
            {
                ClearSelection();
                return;
            }

            var previousMultiplierIndex = _multiplierIndex;
            _multiplierIndex = NoSelection;
            _targets.Clear();

            for (var index = 0; index < _multipliersAvailability.Length; index++)
            {
                var targets = _upgradeService.CreateTargets(_sources, _upgradeService.Multipliers[index]);
                _multipliersAvailability[index] = targets.Count > 0;

                if (targets.Count == 0)
                {
                    continue;
                }

                if (_multiplierIndex == NoSelection || index == previousMultiplierIndex)
                {
                    _multiplierIndex = index;
                    _targets.Clear();
                    _targets.AddRange(targets);
                }
            }

            Panel.SetSource(CreateSourceCardData(), _sources.Count);
            Panel.SetMultiplierStates(_multipliersAvailability, _multiplierIndex);

            ShowTargets();
        }

        private void MultiplierClickHandle(int index)
        {
            if (_multipliersAvailability[index] == false)
            {
                return;
            }

            _multiplierIndex = index;

            Panel.SetMultiplierStates(_multipliersAvailability, _multiplierIndex);

            RebuildTargets();
        }

        private void RefreshTargetsClickHandle()
        {
            if (_multiplierIndex == NoSelection)
            {
                return;
            }

            RebuildTargets();
        }

        private void TargetClickHandle(int index)
        {
            _targetIndex = index;

            Panel.SetSelectedTarget(_targetIndex);

            RefreshExtraAndChances();
        }

        private void ExtraChangeHandle(float value)
        {
            var maxExtra = _upgradeService.GetMaxExtra(_sources, _targets[_targetIndex]);
            _extra = MoneyMath.Clamp(MoneyMath.FromUnits(value), default(Money), maxExtra);

            RefreshChances();
        }

        private void WalletChangeHandle(IWallet<Money> sender, Money delta, Money current)
        {
            if (_isRolling == true || _targetIndex == NoSelection)
            {
                return;
            }

            RefreshExtraAndChances();
        }

        private void UpgradeClickHandle()
        {
            if (_targetIndex == NoSelection || _isRolling == true)
            {
                return;
            }

            _isRolling = true;

            var offer = _upgradeService.CreateOffer(_sources, _targets[_targetIndex], _extra);
            var result = _upgradeService.Upgrade(offer);

            if (result == UpgradeResult.Rejected)
            {
                _isRolling = false;

                RefreshExtraAndChances();
                return;
            }

            Roll(offer, result == UpgradeResult.Success, _rollCancellation.Token).Forget();
        }

        private async UniTaskVoid Roll(UpgradeOffer offer, bool isSuccess, CancellationToken cancellationToken)
        {
            Panel.SetInputBlocked(true);

            var isCanceled = await Panel
                .PlayRoll(offer.Chance, isSuccess, _upgradeConfig.RollTurns, _upgradeConfig.RollDuration, cancellationToken)
                .SuppressCancellationThrow();

            if (isCanceled == true || Panel.gameObject.activeInHierarchy == false)
            {
                return;
            }

            Panel.PlayResult(isSuccess, GetRarityColor(offer.Target));

            isCanceled = await UniTask
                .Delay(TimeSpan.FromSeconds(_upgradeConfig.ResultHoldDuration), DelayType.UnscaledDeltaTime, PlayerLoopTiming.Update, cancellationToken)
                .SuppressCancellationThrow();

            if (isCanceled == true)
            {
                return;
            }

            _isRolling = false;

            RefreshSkins();
            ClearSelection();
            Panel.ResetResult();
            Panel.SetInputBlocked(false);
        }

        private void RebuildTargets()
        {
            _targets.Clear();
            _targets.AddRange(_upgradeService.CreateTargets(_sources, _upgradeService.Multipliers[_multiplierIndex]));

            if (_targets.Count == 0)
            {
                _multipliersAvailability[_multiplierIndex] = false;

                Panel.SetMultiplierStates(_multipliersAvailability, _multiplierIndex);
            }

            ShowTargets();
        }

        private void ShowTargets()
        {
            Panel.SetRefreshInteractable(_multiplierIndex != NoSelection);

            if (_targets.Count == 0)
            {
                _targetIndex = NoSelection;
                _extra = default(Money);

                Panel.SetTargetsEmpty();
                Panel.SetTargetEmpty();
                Panel.SetExtraRange(0f);
                Panel.SetExtra(_extra.ToUnits());
                Panel.SetUpgradeInteractable(false);
                return;
            }

            _targetIndex = 0;
            _targetsData.Clear();

            foreach (var target in _targets)
            {
                _targetsData.Add(CreateTargetData(target));
            }

            Panel.SetTargets(_targetsData);
            Panel.SetSelectedTarget(_targetIndex);
            Panel.SetUpgradeInteractable(true);

            RefreshExtraAndChances();
        }

        private void RefreshExtraAndChances()
        {
            var maxExtra = _upgradeService.GetMaxExtra(_sources, _targets[_targetIndex]);
            _extra = MoneyMath.Clamp(_extra, default(Money), maxExtra);

            Panel.SetExtraRange(maxExtra.ToUnits());
            Panel.SetExtra(_extra.ToUnits());

            RefreshChances();
        }

        private void RefreshChances()
        {
            _chances.Clear();

            foreach (var target in _targets)
            {
                _chances.Add(_upgradeService.GetChance(_sources, target, _extra));
            }

            Panel.SetTargetChances(_chances);
            Panel.SetTarget(CreateCardData(_targets[_targetIndex]), _chances[_targetIndex]);
        }

        private void ClearSelection()
        {
            _sources.Clear();
            _multiplierIndex = NoSelection;
            _targets.Clear();
            Array.Clear(_multipliersAvailability, 0, _multipliersAvailability.Length);

            _skinPicker.RefreshStates();
            Panel.SetSourceEmpty();
            Panel.SetMultiplierStates(_multipliersAvailability, _multiplierIndex);

            ShowTargets();
        }

        private void RefreshSkins()
        {
            _skinPicker.SetSkins(_inventoryService.AllSkins);
        }

        private void InventoryChangeHandle(InventoryChange change)
        {
            if (_isRolling == true)
            {
                return;
            }

            RefreshSkins();

            var removedCount = 0;

            foreach (var skin in change.Removed)
            {
                removedCount += _sources.RemoveAll(source => source.Id == skin.Id);
            }

            if (removedCount > 0)
            {
                RefreshSources();
            }
        }

        private UpgradeSkinCard.Data CreateCardData(Skin skin)
        {
            var skinConfig = _skinsDatabaseService.GetSkinConfigById(skin.ConfigId);

            return new UpgradeSkinCard.Data()
            {
                Icon = (Sprite)skinConfig.ContextData.SpriteSource.Asset,
                Name = skinConfig.Name,
                Price = skin.Price.ToUnits(),
                RarityColor = GetRarityColor(skin),
            };
        }

        private UpgradeSkinCard.Data CreateSourceCardData()
        {
            var data = CreateCardData(_sources[0]);
            data.Price = _upgradeService.GetSourcesPrice(_sources).ToUnits();

            return data;
        }

        private Color GetRarityColor(Skin skin)
        {
            var rarity = _skinsDatabaseService.GetSkinRarity(skin);

            return _skinsUIContextDataService.GetRarityVisual(rarity).RarityMainColor;
        }

        private UpgradeTargetOption.Data CreateTargetData(Skin skin)
        {
            var skinConfig = _skinsDatabaseService.GetSkinConfigById(skin.ConfigId);

            return new UpgradeTargetOption.Data()
            {
                Icon = (Sprite)skinConfig.ContextData.SpriteSource.Asset,
                Name = skinConfig.Name,
                Price = skin.Price.ToUnits(),
                RarityColor = GetRarityColor(skin),
                Chance = _upgradeService.GetChance(_sources, skin, _extra),
            };
        }

        protected override void StopPresentingInternal()
        {
            _rollCancellation.Cancel();
            _rollCancellation.Dispose();
            _isRolling = false;

            _skinPicker.SkinClicked -= SkinClickHandle;
            _skinPicker.Stop();

            Panel.MultiplierClicked -= MultiplierClickHandle;
            Panel.UpgradeClicked -= UpgradeClickHandle;
            Panel.TargetClicked -= TargetClickHandle;
            Panel.RefreshTargetsClicked -= RefreshTargetsClickHandle;
            Panel.ExtraChanged -= ExtraChangeHandle;

            _inventoryService.Changed -= InventoryChangeHandle;
            _wallet.Changed -= WalletChangeHandle;

            Panel.SetInputBlocked(false);
        }
    }
}
