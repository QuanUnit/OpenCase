using System;
using System.Collections.Generic;
using System.Linq;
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
using QCore.UISystem.Services;
using Shared.Economy;
using Shared.Lifecycle;

namespace Features.Upgrade.UI.Presenters
{
    public class UpgradeSubPanelPresenter : PanelPresenter<UpgradeSubPanel>
    {
        private const int NoSelection = -1;

        private readonly IUpgradeService _upgradeService;
        private readonly IInventoryService _inventoryService;
        private readonly IWallet<Money> _wallet;
        private readonly UpgradeConfig _upgradeConfig;
        private readonly ISkinCardDataFactory _skinCardDataFactory;
        private readonly IUIPanelsService _panelsService;
        private readonly ISkinLockService _skinLockService;
        private readonly IRevealGate _revealGate;
        private readonly List<Skin> _sources = new List<Skin>();
        private readonly List<Skin> _targets = new List<Skin>();
        private readonly List<SkinCardData> _targetsData = new List<SkinCardData>();

        private bool[] _multipliersAvailability;
        private int _multiplierIndex = NoSelection;
        private int _targetIndex = NoSelection;
        private Money _extra;
        private bool _isRolling;
        private IDisposable _revealHold;
        private CancellationTokenSource _rollCancellation;
        private SkinPickerController _skinPicker;

        public UpgradeSubPanelPresenter(IUpgradeService upgradeService, IInventoryService inventoryService, IWallet<Money> wallet, UpgradeConfig upgradeConfig, ISkinCardDataFactory skinCardDataFactory, IUIPanelsService panelsService, ISkinLockService skinLockService, IRevealGate revealGate)
        {
            _upgradeService = upgradeService;
            _inventoryService = inventoryService;
            _wallet = wallet;
            _upgradeConfig = upgradeConfig;
            _skinCardDataFactory = skinCardDataFactory;
            _panelsService = panelsService;
            _skinLockService = skinLockService;
            _revealGate = revealGate;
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
            _skinLockService.Changed += SkinLockChangeHandle;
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
            _revealHold = _revealGate.Hold();

            var offer = _upgradeService.CreateOffer(_sources, _targets[_targetIndex], _extra);
            var result = _upgradeService.Upgrade(offer);

            if (result == UpgradeResult.Rejected)
            {
                _isRolling = false;
                _revealHold.Dispose();

                RefreshExtraAndChances();
                return;
            }

            Panel.ScrollToTop();

            Roll(offer, result == UpgradeResult.Success, _revealHold, _rollCancellation.Token).Forget();
        }

        private async UniTaskVoid Roll(UpgradeOffer offer, bool isSuccess, IDisposable revealHold, CancellationToken cancellationToken)
        {
            try
            {
                Panel.SetInputBlocked(true);

                var isCanceled = await Panel
                    .PlayRoll(offer.Chance, isSuccess, _upgradeConfig.RollTurns, _upgradeConfig.RollDuration, cancellationToken)
                    .SuppressCancellationThrow();

                if (isCanceled == true || Panel.gameObject.activeInHierarchy == false)
                {
                    return;
                }

                Panel.PlayResult(isSuccess, _skinCardDataFactory.Create(offer.Target));

                var holdDuration = isSuccess == true ? _upgradeConfig.WinHoldDuration : _upgradeConfig.ResultHoldDuration;

                isCanceled = await UniTask
                    .Delay(TimeSpan.FromSeconds(holdDuration), DelayType.UnscaledDeltaTime, PlayerLoopTiming.Update, cancellationToken)
                    .SuppressCancellationThrow();

                if (isCanceled == true)
                {
                    return;
                }

                if (isSuccess == false)
                {
                    isCanceled = await Panel
                        .PlayLostFadeOut(_upgradeConfig.LostFadeDuration, cancellationToken)
                        .SuppressCancellationThrow();

                    if (isCanceled == true)
                    {
                        return;
                    }
                }

                _isRolling = false;

                RefreshSkins();
                ClearSelection();
                Panel.ResetResult();
                Panel.SetInputBlocked(false);

                if (isSuccess == true)
                {
                    _skinPicker.CloseDropdowns();

                    var request = new SkinRevealRequest(new[] { offer.Target }, SkinRevealKind.Upgrade, offer.Sources, offer.Extra);

                    _panelsService.OpenWithPayload<SkinRevealPanel, SkinRevealRequest>(request);
                }
            }
            finally
            {
                revealHold.Dispose();
            }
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
                _targetsData.Add(_skinCardDataFactory.Create(target));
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
            var target = _targets[_targetIndex];

            Panel.SetTarget(_skinCardDataFactory.Create(target), _upgradeService.GetChance(_sources, target, _extra));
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
            _skinPicker.SetSkins(_inventoryService.AllSkins.Where(skin => _skinLockService.IsLocked(skin.Id) == false));
        }

        private void SkinLockChangeHandle()
        {
            if (_isRolling == true)
            {
                return;
            }

            RefreshSkins();

            var removedCount = _sources.RemoveAll(source => _skinLockService.IsLocked(source.Id) == true);

            if (removedCount > 0)
            {
                RefreshSources();
            }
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

        private SkinCardData CreateSourceCardData()
        {
            return _skinCardDataFactory.Create(_sources[0], _upgradeService.GetSourcesPrice(_sources));
        }

        protected override void StopPresentingInternal()
        {
            _rollCancellation.Cancel();
            _rollCancellation.Dispose();
            _isRolling = false;
            _revealHold?.Dispose();

            _skinPicker.SkinClicked -= SkinClickHandle;
            _skinPicker.Stop();

            Panel.MultiplierClicked -= MultiplierClickHandle;
            Panel.UpgradeClicked -= UpgradeClickHandle;
            Panel.TargetClicked -= TargetClickHandle;
            Panel.RefreshTargetsClicked -= RefreshTargetsClickHandle;
            Panel.ExtraChanged -= ExtraChangeHandle;

            _inventoryService.Changed -= InventoryChangeHandle;
            _skinLockService.Changed -= SkinLockChangeHandle;
            _wallet.Changed -= WalletChangeHandle;

            Panel.SetInputBlocked(false);
        }
    }
}
