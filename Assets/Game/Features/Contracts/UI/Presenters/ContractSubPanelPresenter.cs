using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using Features.Contracts.Configs;
using Features.Contracts.Data;
using Features.Contracts.Services;
using Features.Contracts.UI.Panels;
using Features.Inventory.Data;
using Features.Inventory.Services;
using Features.Inventory.UI.Panels;
using Features.Inventory.UI.Presenters;
using Features.Skins.Configs;
using Features.Skins.Data;
using Features.Skins.Services;
using QCore.UISystem.Presenters;
using QCore.UISystem.Services;
using Shared.Economy;
using Shared.Lifecycle;
using UnityEngine;

namespace Features.Contracts.UI.Presenters
{
    public class ContractSubPanelPresenter : PanelPresenter<ContractSubPanel>
    {
        private readonly IContractService _contractService;
        private readonly IInventoryService _inventoryService;
        private readonly ISkinsDatabaseService _skinsDatabaseService;
        private readonly ContractConfig _contractConfig;
        private readonly ISkinCardDataFactory _skinCardDataFactory;
        private readonly IUIPanelsService _panelsService;
        private readonly ISkinLockService _skinLockService;
        private readonly IRevealGate _revealGate;

        private readonly List<Skin> _inputs = new List<Skin>();
        private bool _isExecuting;
        private IDisposable _revealHold;
        private CancellationTokenSource _executeCancellation;
        private SkinPickerController _skinPicker;

        public ContractSubPanelPresenter(IContractService contractService, IInventoryService inventoryService, ISkinsDatabaseService skinsDatabaseService, ContractConfig contractConfig, ISkinCardDataFactory skinCardDataFactory, IUIPanelsService panelsService, ISkinLockService skinLockService, IRevealGate revealGate)
        {
            _contractService = contractService;
            _inventoryService = inventoryService;
            _skinsDatabaseService = skinsDatabaseService;
            _contractConfig = contractConfig;
            _skinCardDataFactory = skinCardDataFactory;
            _panelsService = panelsService;
            _skinLockService = skinLockService;
            _revealGate = revealGate;
        }

        protected override void StartPresentingInternal()
        {
            _executeCancellation = new CancellationTokenSource();

            _skinPicker = new SkinPickerController(Panel.SkinPicker, _skinCardDataFactory);
            _skinPicker.SkinClicked += SkinClickHandle;
            _skinPicker.Start(GetCardState);

            Panel.SlotClicked += SlotClickHandle;
            Panel.SignClicked += SignClickHandle;
            Panel.SignatureClearClicked += SignatureClearClickHandle;
            Panel.SignatureConfirmClicked += SignatureConfirmClickHandle;
            Panel.SignatureCancelClicked += SignatureCancelClickHandle;
            Panel.SignatureCoverageChanged += SignatureCoverageChangeHandle;

            _inventoryService.Changed += InventoryChangeHandle;
            _skinLockService.Changed += SkinLockChangeHandle;

            Panel.HideSignature();
            Panel.SetInputBlocked(false);

            Refresh();
        }

        private SkinCardState GetCardState(Skin skin)
        {
            return _contractService.CanAdd(_inputs, skin) == true ? SkinCardState.Normal : SkinCardState.Unavailable;
        }

        private void SkinClickHandle(Skin skin)
        {
            if (_contractService.CanAdd(_inputs, skin) == false)
            {
                return;
            }

            _inputs.Add(skin);

            if (_inputs.Count == 1)
            {
                _skinPicker.Model.ApplyAutoRarity(_skinsDatabaseService.GetSkinRarity(skin));
            }

            Refresh();
        }

        private void SlotClickHandle(int index)
        {
            if (index >= _inputs.Count)
            {
                return;
            }

            _inputs.RemoveAt(index);

            Refresh();
        }

        private void SignClickHandle()
        {
            if (_inputs.Count != _contractService.InputsCount)
            {
                return;
            }

            Panel.ShowSignature();
        }

        private void SignatureClearClickHandle()
        {
            Panel.ClearSignature();
            Panel.SetSignatureProgress(0f);
        }

        private void SignatureCoverageChangeHandle(float coverage)
        {
            if (_isExecuting == true)
            {
                return;
            }

            Panel.SetSignatureProgress(Mathf.Min(coverage / _contractConfig.MinInkCoverage, 1f));
        }

        private void SignatureCancelClickHandle()
        {
            Panel.HideSignature();
        }

        private void SignatureConfirmClickHandle()
        {
            if (_isExecuting == true)
            {
                return;
            }

            Execute(_executeCancellation.Token).Forget();
        }

        private async UniTaskVoid Execute(CancellationToken cancellationToken)
        {
            _isExecuting = true;
            Panel.SetSignatureButtonsInteractable(false);

            var revealHold = _revealGate.Hold();
            _revealHold = revealHold;

            try
            {
                var isExecuted = _contractService.TryExecute(_inputs, out var result);

                if (isExecuted == false)
                {
                    _isExecuting = false;
                    Panel.HideSignature();
                    RemoveMissingInputs();
                    Refresh();
                    return;
                }

                var inputs = _inputs.ToArray();

                _inputs.Clear();
                Panel.SetInputBlocked(true);

                var isCanceled = await UniTask
                    .Delay(TimeSpan.FromSeconds(_contractConfig.ResultRevealDelay), DelayType.UnscaledDeltaTime, PlayerLoopTiming.Update, cancellationToken)
                    .SuppressCancellationThrow();

                if (isCanceled == true || Panel.gameObject.activeInHierarchy == false)
                {
                    return;
                }

                _isExecuting = false;

                Panel.HideSignature();
                Panel.SetInputBlocked(false);

                Refresh();

                _skinPicker.CloseDropdowns();

                var request = new SkinRevealRequest(new[] { result }, SkinRevealKind.Contract, inputs, default(Money));

                _panelsService.OpenWithPayload<SkinRevealPanel, SkinRevealRequest>(request);
            }
            finally
            {
                revealHold.Dispose();
            }
        }

        private void Refresh()
        {
            if (_inputs.Count == 0)
            {
                _skinPicker.Model.ReleaseAutoRarity();
            }

            for (var index = 0; index < Panel.SlotsCount; index++)
            {
                if (index < _inputs.Count)
                {
                    Panel.SetSlot(index, _skinCardDataFactory.Create(_inputs[index]));
                    continue;
                }

                Panel.SetSlotEmpty(index, index == _inputs.Count);
            }

            RefreshSkins();

            var outcomes = _contractService
                .GetOutcomes(_inputs)
                .Select(outcome => CreateOutcomeData(outcome))
                .ToList();

            Panel.SetOutcomes(outcomes);
            Panel.SetSummary(
                _inputs.Count,
                _contractService.InputsCount,
                MoneyMath.Sum(_inputs.Select(input => input.Price)).ToUnits(),
                _contractService.GetOutcomePriceBounds(_inputs),
                outcomes.Count > 0);
            Panel.SetSignInteractable(_inputs.Count == _contractService.InputsCount);
        }

        private void RefreshSkins()
        {
            var skins = _inventoryService.AllSkins
                .Where(skin => _inputs.Exists(input => input.Id == skin.Id) == false)
                .Where(skin => _skinLockService.IsLocked(skin.Id) == false);

            _skinPicker.SetSkins(skins);
        }

        private void RemoveMissingInputs()
        {
            _inputs.RemoveAll(input => _inventoryService.TryGet(input.Id, out _) == false);
        }

        private void InventoryChangeHandle(InventoryChange change)
        {
            if (_isExecuting == true)
            {
                RefreshSkins();
                return;
            }

            foreach (var skin in change.Removed)
            {
                _inputs.RemoveAll(input => input.Id == skin.Id);
            }

            Refresh();
        }

        private void SkinLockChangeHandle()
        {
            if (_isExecuting == true)
            {
                RefreshSkins();
                return;
            }

            _inputs.RemoveAll(input => _skinLockService.IsLocked(input.Id) == true);

            Refresh();
        }

        private ContractOutcomeView.Data CreateOutcomeData(ContractOutcome outcome)
        {
            return new ContractOutcomeView.Data()
            {
                Card = _skinCardDataFactory.Create(outcome.Config),
                Chance = outcome.Chance,
            };
        }

        protected override void StopPresentingInternal()
        {
            _executeCancellation.Cancel();
            _executeCancellation.Dispose();
            _isExecuting = false;
            _revealHold?.Dispose();

            _skinPicker.SkinClicked -= SkinClickHandle;
            _skinPicker.Stop();

            Panel.SlotClicked -= SlotClickHandle;
            Panel.SignClicked -= SignClickHandle;
            Panel.SignatureClearClicked -= SignatureClearClickHandle;
            Panel.SignatureConfirmClicked -= SignatureConfirmClickHandle;
            Panel.SignatureCancelClicked -= SignatureCancelClickHandle;
            Panel.SignatureCoverageChanged -= SignatureCoverageChangeHandle;

            _inventoryService.Changed -= InventoryChangeHandle;
            _skinLockService.Changed -= SkinLockChangeHandle;

            Panel.HideSignature();
            Panel.SetInputBlocked(false);
        }
    }
}
