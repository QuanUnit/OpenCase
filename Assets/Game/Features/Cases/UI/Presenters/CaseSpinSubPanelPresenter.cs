using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Features.Cases.Configs;
using Features.Cases.Data;
using Features.Cases.Services;
using Features.Cases.UI.Panels;
using Features.Inventory.Data;
using Features.Inventory.Services;
using Features.Inventory.UI.Panels;
using Features.Skins.Data;
using Features.Skins.Services;
using Features.SlotMachine.Data;
using Features.SlotMachine.UI;
using Features.Wallet.Services;
using QCore.UISystem.Presenters;
using QCore.UISystem.Services;
using Shared.Economy;
using Shared.Tools.Random;
using UnityEngine;

namespace Features.Cases.UI.Presenters
{
    public class CaseSpinSubPanelPresenter : PanelPresenter<CaseSpinSubPanel>, IPanelPresenterWithPayload<CaseId>
    {
        private readonly ICasesDatabaseService _casesDatabaseService;
        private readonly IUIPanelsService _panelsService;
        private readonly ISkinsDatabaseService _skinsDatabaseService;
        private readonly ISkinCardDataFactory _skinCardDataFactory;
        private readonly IWallet<Money> _wallet;
        private readonly ICaseOpeningService _caseOpeningService;
        private readonly IRandomSource _random;
        private readonly CaseSpinConfig _caseSpinConfig;

        private CaseConfig _caseConfig;
        private bool _isPresenting;
        private bool _isSpinning;
        private int _spinRunId;
        private int _count;

        public CaseSpinSubPanelPresenter(ICasesDatabaseService casesDatabaseService, IUIPanelsService panelsService, ISkinsDatabaseService skinsDatabaseService, ISkinCardDataFactory skinCardDataFactory, IWallet<Money> wallet, ICaseOpeningService caseOpeningService, IRandomSource random, CaseSpinConfig caseSpinConfig)
        {
            _casesDatabaseService = casesDatabaseService;
            _panelsService = panelsService;
            _skinsDatabaseService = skinsDatabaseService;
            _skinCardDataFactory = skinCardDataFactory;
            _wallet = wallet;
            _caseOpeningService = caseOpeningService;
            _random = random;
            _caseSpinConfig = caseSpinConfig;
            _count = caseSpinConfig.MinCount;
        }

        protected override void StartPresentingInternal()
        {
            Panel.SpinClicked += SpinClickHandle;
            Panel.BackClicked += BackClickHandle;
            Panel.CountSelected += CountSelectHandle;
            _wallet.Changed += WalletChangeHandle;

            _isPresenting = true;
            _isSpinning = false;

            Panel.SetCaseView(_caseConfig.Name);
            Panel.SetCaseContents(CreateCaseContents());
            Panel.SetCountOptions(_caseSpinConfig.MinCount, _caseSpinConfig.MaxCount);
            Panel.PrewarmSlotMachines(_caseSpinConfig.MaxCount);
            Panel.SetSpinState(false);

            ApplyCount(_count);
        }

        public void SetPayload(CaseId payload)
        {
            _caseConfig = _casesDatabaseService.GetCaseById(payload);
        }

        private IReadOnlyList<SkinCardData> CreateCaseContents()
        {
            var skinConfigs = _caseConfig.SkinsMapEntries.Entries
                .Select(entry => _skinsDatabaseService.GetSkinConfigById(entry.Key.Id))
                .Distinct()
                .OrderByDescending(skinConfig => skinConfig.Rarity)
                .ThenBy(skinConfig => skinConfig.Name);

            var items = new List<SkinCardData>();

            foreach (var skinConfig in skinConfigs)
            {
                items.Add(_skinCardDataFactory.Create(skinConfig));
            }

            return items;
        }

        private void ApplyCount(int count)
        {
            _count = Mathf.Clamp(count, _caseSpinConfig.MinCount, _caseSpinConfig.MaxCount);

            Panel.SetSelectedCount(_count);
            Panel.SetSpinPrice(_caseOpeningService.GetTotalPrice(_caseConfig.Id, _count).ToUnits());
            Panel.PrepareSlotMachines(_count);

            RefreshAffordability();
        }

        private void RefreshAffordability()
        {
            Panel.SetSpinAffordable(CanSpinCase());
        }

        private void CountSelectHandle(int count)
        {
            if (_isSpinning == true || count == _count)
            {
                return;
            }

            ApplyCount(count);
        }

        private void WalletChangeHandle(IWallet<Money> sender, Money delta, Money current)
        {
            RefreshAffordability();
        }

        private void BackClickHandle()
        {
            _isSpinning = false;
            _spinRunId++;
            Panel.StopSlotMachines();

            _panelsService.Close(Panel.GetType());
        }

        private void SpinClickHandle()
        {
            if (_isPresenting == false || _isSpinning == true || CanSpinCase() == false)
            {
                return;
            }

            var count = _count;

            if (_caseOpeningService.TryOpen(_caseConfig.Id, count, out var skins) == false)
            {
                return;
            }

            var winSlots = new List<SlotData>(count);

            foreach (var skin in skins)
            {
                winSlots.Add(new SlotData(skin.ConfigId));
            }

            _isSpinning = true;
            Panel.SetSpinState(true);

            var slotMachines = Panel.PrepareSlotMachines(count);
            Panel.HideIdleHint();

            _spinRunId++;
            RunSpins(slotMachines, winSlots, skins, _spinRunId).Forget();
        }

        private async UniTaskVoid RunSpins(IReadOnlyList<HorizontalSlotMachine> slotMachines, IReadOnlyList<SlotData> winSlots, IReadOnlyList<Skin> skins, int spinRunId)
        {
            var isMultiple = slotMachines.Count > 1;
            var spins = new List<UniTask>(slotMachines.Count);
            var isCompleted = false;

            try
            {
                for (var index = 0; index < slotMachines.Count; index++)
                {
                    var extraData = new HorizontalSlotMachine.ExtraData(index * _caseSpinConfig.SpinStagger, isMultiple);

                    spins.Add(slotMachines[index].Spin(winSlots[index], DefineSecondarySlotData, ConfigureSlot, extraData));
                }

                await UniTask.WhenAll(spins);

                isCompleted = true;
            }
            catch (Exception exception) when (exception is OperationCanceledException == false)
            {
                Debug.LogException(exception);
            }
            finally
            {
                if (_isPresenting == true && spinRunId == _spinRunId)
                {
                    _isSpinning = false;
                    Panel.SetSpinState(false);
                    RefreshAffordability();
                }
            }

            if (isCompleted == true && _isPresenting == true && spinRunId == _spinRunId)
            {
                OpenReveal(skins);
            }
        }

        private void OpenReveal(IReadOnlyList<Skin> skins)
        {
            var totalPrice = _caseOpeningService.GetTotalPrice(_caseConfig.Id, skins.Count);
            var repeat = new SkinRevealRepeat(totalPrice, CanSpinCase, SpinClickHandle);
            var request = new SkinRevealRequest(skins, SkinRevealKind.CaseDrop, repeat);

            _panelsService.OpenWithPayload<SkinRevealPanel, SkinRevealRequest>(request);
        }

        private bool CanSpinCase()
        {
            if (_isPresenting == false)
            {
                return false;
            }

            return _caseOpeningService.CanOpen(_caseConfig.Id, _count);
        }

        private SlotData DefineSecondarySlotData()
        {
            var skinConfig = _caseConfig.SkinsMapEntries.GetRandom(_random);

            return new SlotData(skinConfig.Id);
        }

        private void ConfigureSlot(Slot slot, SlotData slotData)
        {
            var skinConfig = _skinsDatabaseService.GetSkinConfigById(slotData.ItemId);

            ((SkinSlot)slot).SetData(_skinCardDataFactory.Create(skinConfig));
        }

        protected override void StopPresentingInternal()
        {
            Panel.SpinClicked -= SpinClickHandle;
            Panel.BackClicked -= BackClickHandle;
            Panel.CountSelected -= CountSelectHandle;
            _wallet.Changed -= WalletChangeHandle;

            _isPresenting = false;
            _isSpinning = false;
            _spinRunId++;

            Panel.StopSlotMachines();
        }
    }
}
