using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using Features.Contracts.Configs;
using Features.Contracts.Services;
using Features.Contracts.UI.Panels;
using Features.Inventory.Services;
using Features.Inventory.UI.Panels;
using Features.Inventory.UI.Presenters;
using Features.Skins.Configs;
using Features.Skins.Data;
using Features.Skins.Services;
using QCore.UISystem.Presenters;
using UnityEngine;

namespace Features.Contracts.UI.Presenters
{
    public class ContractSubPanelPresenter : PanelPresenter<ContractSubPanel>
    {
        private readonly IContractService _contractService;
        private readonly IInventoryService _inventoryService;
        private readonly ISkinsDatabaseService _skinsDatabaseService;
        private readonly ISkinsUIContextDataService _skinsUIContextDataService;
        private readonly ContractConfig _contractConfig;
        private readonly ISkinCardDataFactory _skinCardDataFactory;

        private readonly List<Skin> _inputs = new List<Skin>();
        private bool _isExecuting;
        private CancellationTokenSource _executeCancellation;
        private SkinPickerController _skinPicker;

        public ContractSubPanelPresenter(IContractService contractService, IInventoryService inventoryService, ISkinsDatabaseService skinsDatabaseService, ISkinsUIContextDataService skinsUIContextDataService, ContractConfig contractConfig, ISkinCardDataFactory skinCardDataFactory)
        {
            _contractService = contractService;
            _inventoryService = inventoryService;
            _skinsDatabaseService = skinsDatabaseService;
            _skinsUIContextDataService = skinsUIContextDataService;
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

            _inventoryService.Added += SkinAddHandle;
            _inventoryService.Removed += SkinRemoveHandle;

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

            Panel.HideSignature();
            Panel.SetInputBlocked(true);
            Panel.ShowResult(new ContractResultView.Data()
            {
                Icon = (Sprite)config.ContextData.SpriteSource.Asset,
                Name = config.Name,
                Price = result.Price,
                RarityColor = GetRarityColor(config.Rarity),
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
                    var config = _skinsDatabaseService.GetSkinConfigById(_inputs[index].ConfigId);
                    Panel.SetSlot(index, (Sprite)config.ContextData.SpriteSource.Asset, GetRarityColor(config.Rarity));
                    continue;
                }

                Panel.SetSlotEmpty(index);
            }

            var outcomes = _contractService
                .GetOutcomes(_inputs)
                .Select(outcome => new ContractOutcomeView.Data()
                {
                    Icon = (Sprite)outcome.Config.ContextData.SpriteSource.Asset,
                    Name = outcome.Config.Name,
                    Chance = outcome.Chance,
                    RarityColor = GetRarityColor(outcome.Config.Rarity),
                })
                .ToList();

            Panel.SetOutcomes(outcomes);
            Panel.SetSummary(_inputs.Count, _contractService.InputsCount, _inputs.Sum(input => input.Price));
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

        private void SkinAddHandle(Skin skin)
        {
            if (_isExecuting == true)
            {
                RefreshSkins();
                return;
            }

            Refresh();
        }

        private void SkinRemoveHandle(Skin skin)
        {
            if (_isExecuting == true)
            {
                RefreshSkins();
                return;
            }

            _inputs.RemoveAll(input => input.Id == skin.Id);

            Refresh();
        }

        private Color GetRarityColor(Rarity rarity)
        {
            return _skinsUIContextDataService.GetRarityVisual(rarity).RarityMainColor;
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

            _inventoryService.Added -= SkinAddHandle;
            _inventoryService.Removed -= SkinRemoveHandle;

            Panel.HideSignature();
            Panel.HideResult();
            Panel.SetInputBlocked(false);
        }
    }
}
