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
using Shared.Economy;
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

        private readonly List<Skin> _inputs = new List<Skin>();
        private bool _isExecuting;
        private CancellationTokenSource _executeCancellation;
        private SkinPickerController _skinPicker;

        public ContractSubPanelPresenter(IContractService contractService, IInventoryService inventoryService, ISkinsDatabaseService skinsDatabaseService, ContractConfig contractConfig, ISkinCardDataFactory skinCardDataFactory)
        {
            _contractService = contractService;
            _inventoryService = inventoryService;
            _skinsDatabaseService = skinsDatabaseService;
            _contractConfig = contractConfig;
            _skinCardDataFactory = skinCardDataFactory;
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
            Panel.ResultCloseClicked += ResultCloseClickHandle;

            _inventoryService.Changed += InventoryChangeHandle;

            Panel.HideSignature();
            Panel.HideResult();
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
            Panel.SetSignatureConfirmInteractable(false);
        }

        private void SignatureCoverageChangeHandle(float coverage)
        {
            if (_isExecuting == true)
            {
                return;
            }

            Panel.SetSignatureConfirmInteractable(coverage >= _contractConfig.MinInkCoverage);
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

            var isExecuted = _contractService.TryExecute(_inputs, out var result);

            if (isExecuted == false)
            {
                _isExecuting = false;
                Panel.HideSignature();
                RemoveMissingInputs();
                Refresh();
                return;
            }

            _inputs.Clear();

            var isCanceled = await UniTask
                .Delay(TimeSpan.FromSeconds(_contractConfig.ResultRevealDelay), DelayType.UnscaledDeltaTime, PlayerLoopTiming.Update, cancellationToken)
                .SuppressCancellationThrow();

            if (isCanceled == true || Panel.gameObject.activeInHierarchy == false)
            {
                return;
            }

            var config = _skinsDatabaseService.GetSkinConfigById(result.ConfigId);
            var presentation = _skinCardDataFactory.CreatePresentation(config);

            Panel.HideSignature();
            Panel.SetInputBlocked(true);
            Panel.ShowResult(new ContractResultView.Data()
            {
                Icon = (Sprite)presentation.Config.ContextData.SpriteSource.Asset,
                Name = presentation.Name,
                Price = result.Price.ToUnits(),
                RarityColor = presentation.RarityColor,
            });

            Refresh();
        }

        private void ResultCloseClickHandle()
        {
            _isExecuting = false;

            Panel.HideResult();
            Panel.SetInputBlocked(false);
        }

        private void Refresh()
        {
            if (_inputs.Count == 0)
            {
                _skinPicker.Model.ReleaseAutoRarity();
            }

            RefreshSkins();

            for (var index = 0; index < Panel.SlotsCount; index++)
            {
                if (index < _inputs.Count)
                {
                    var presentation = _skinCardDataFactory.CreatePresentation(_inputs[index]);
                    Panel.SetSlot(index, (Sprite)presentation.Config.ContextData.SpriteSource.Asset, presentation.RarityColor);
                    continue;
                }

                Panel.SetSlotEmpty(index);
            }

            var outcomes = _contractService
                .GetOutcomes(_inputs)
                .Select(outcome => CreateOutcomeData(outcome))
                .ToList();

            Panel.SetOutcomes(outcomes);
            Panel.SetSummary(_inputs.Count, _contractService.InputsCount, MoneyMath.Sum(_inputs.Select(input => input.Price)).ToUnits());
            Panel.SetSignInteractable(_inputs.Count == _contractService.InputsCount);
        }

        private void RefreshSkins()
        {
            var skins = _inventoryService.AllSkins.Where(skin => _inputs.Exists(input => input.Id == skin.Id) == false);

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

        private ContractOutcomeView.Data CreateOutcomeData(ContractOutcome outcome)
        {
            var presentation = _skinCardDataFactory.CreatePresentation(outcome.Config);

            return new ContractOutcomeView.Data()
            {
                Icon = (Sprite)presentation.Config.ContextData.SpriteSource.Asset,
                Name = presentation.Name,
                Chance = outcome.Chance,
                RarityColor = presentation.RarityColor,
            };
        }

        protected override void StopPresentingInternal()
        {
            _executeCancellation.Cancel();
            _executeCancellation.Dispose();
            _isExecuting = false;

            _skinPicker.SkinClicked -= SkinClickHandle;
            _skinPicker.Stop();

            Panel.SlotClicked -= SlotClickHandle;
            Panel.SignClicked -= SignClickHandle;
            Panel.SignatureClearClicked -= SignatureClearClickHandle;
            Panel.SignatureConfirmClicked -= SignatureConfirmClickHandle;
            Panel.SignatureCancelClicked -= SignatureCancelClickHandle;
            Panel.SignatureCoverageChanged -= SignatureCoverageChangeHandle;
            Panel.ResultCloseClicked -= ResultCloseClickHandle;

            _inventoryService.Changed -= InventoryChangeHandle;

            Panel.HideSignature();
            Panel.HideResult();
            Panel.SetInputBlocked(false);
        }
    }
}
