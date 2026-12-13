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
using Features.Skins.Configs;
using Features.Skins.Data;
using Features.Skins.Services;
using Features.SlotMachine.Data;
using Features.SlotMachine.UI;
using Features.Wallet.Services;
using QCore.UISystem.Presenters;
using QCore.UISystem.Services;
using Shared.ContentLoading;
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
        private readonly IContentLoader _contentLoader;
        private readonly ISkinSellService _skinSellService;
        private readonly ISkinRevealNotifier _skinRevealNotifier;
        private readonly ISkinsUIContextDataService _skinsUIContextDataService;

        private readonly List<SkinSlot> _revealedSlots = new List<SkinSlot>();
        private readonly List<ContentHandle<Sprite>> _iconHandles = new List<ContentHandle<Sprite>>();

        private CaseConfig _caseConfig;
        private SkinRevealSession _session;
        private bool _isPresenting;
        private bool _isSpinning;
        private int _spinRunId;
        private int _count;

        public CaseSpinSubPanelPresenter(ICasesDatabaseService casesDatabaseService, IUIPanelsService panelsService, ISkinsDatabaseService skinsDatabaseService, ISkinCardDataFactory skinCardDataFactory, IWallet<Money> wallet, ICaseOpeningService caseOpeningService, IRandomSource random, CaseSpinConfig caseSpinConfig, IContentLoader contentLoader, ISkinSellService skinSellService, ISkinRevealNotifier skinRevealNotifier, ISkinsUIContextDataService skinsUIContextDataService)
        {
            _casesDatabaseService = casesDatabaseService;
            _panelsService = panelsService;
            _skinsDatabaseService = skinsDatabaseService;
            _skinCardDataFactory = skinCardDataFactory;
            _wallet = wallet;
            _caseOpeningService = caseOpeningService;
            _random = random;
            _caseSpinConfig = caseSpinConfig;
            _contentLoader = contentLoader;
            _skinSellService = skinSellService;
            _skinRevealNotifier = skinRevealNotifier;
            _skinsUIContextDataService = skinsUIContextDataService;
            _count = caseSpinConfig.MinCount;
        }

        protected override void StartPresentingInternal()
        {
            Panel.SpinClicked += SpinClickHandle;
            Panel.BackClicked += BackClickHandle;
            Panel.CountSelected += CountSelectHandle;
            Panel.SellAllClicked += SellAllClickHandle;
            _wallet.Changed += WalletChangeHandle;

            _isPresenting = true;
            _isSpinning = false;

            AcquireCaseIcons();

            var caseContents = CreateCaseContents();
            var caseIcon = new ContentImageSource(_contentLoader, _caseConfig.ContextData.SpriteSource);

            Panel.SetCaseHeader(_caseConfig.Name, caseContents.Count, caseIcon, _caseConfig.ContextData.AccentColor);
            Panel.SetCaseContents(caseContents);
            Panel.SetCountOptions(_caseSpinConfig.MinCount, _caseSpinConfig.MaxCount);
            Panel.PrewarmSlotMachines(_caseSpinConfig.MaxCount);
            Panel.SetSpinState(false);

            ApplyCount(_count);
        }

        public void SetPayload(CaseId payload)
        {
            _caseConfig = _casesDatabaseService.GetCaseById(payload);
        }

        private void AcquireCaseIcons()
        {
            foreach (var skinConfig in GetCaseSkinConfigs())
            {
                _iconHandles.Add(_contentLoader.Acquire<Sprite>(skinConfig.ContextData.SpriteSource));
            }
        }

        private void ReleaseCaseIcons()
        {
            foreach (var handle in _iconHandles)
            {
                handle.Dispose();
            }

            _iconHandles.Clear();
        }

        private IEnumerable<SkinConfig> GetCaseSkinConfigs()
        {
            return _caseConfig.SkinsMapEntries.Entries
                .Select(entry => _skinsDatabaseService.GetSkinConfigById(entry.Key.Id))
                .Distinct();
        }

        private IReadOnlyList<SkinCardData> CreateCaseContents()
        {
            var skinConfigs = GetCaseSkinConfigs()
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

            ClearReveal();

            Panel.SetSelectedCount(_count);
            Panel.SetSpinPrice(_caseOpeningService.GetTotalPrice(_caseConfig.Id, _count).ToUnits());
            Panel.PrepareSlotMachines(_count, _caseSpinConfig.GetSpinScale(_count), DefineSecondarySlotData, ConfigureSlot);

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
            ClearReveal();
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
            var isRevealed = _session != null;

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
            _spinRunId++;
            ClearReveal();
            Panel.SetSpinState(true);
            Panel.ScrollToSlotMachines();

            RunSpins(count, winSlots, skins, isRevealed, _spinRunId).Forget();
        }

        private async UniTaskVoid RunSpins(int count, IReadOnlyList<SlotData> winSlots, IReadOnlyList<Skin> skins, bool isRevealed, int spinRunId)
        {
            try
            {
                if (isRevealed == true)
                {
                    Panel.FadeOutSlotMachines(_caseSpinConfig.RespinFadeDuration);

                    await UniTask.Delay(TimeSpan.FromSeconds(_caseSpinConfig.RespinFadeDuration), true);

                    if (IsCurrentRun(spinRunId) == false)
                    {
                        return;
                    }
                }

                var slotMachines = Panel.PrepareSlotMachines(count, _caseSpinConfig.GetSpinScale(count), DefineSecondarySlotData, ConfigureSlot);
                var spins = new List<UniTask>(slotMachines.Count);

                Panel.ShowSlotMachines();
                Panel.PlayCaseIconPunch();

                for (var index = 0; index < slotMachines.Count; index++)
                {
                    var extraData = new HorizontalSlotMachine.ExtraData(index * _caseSpinConfig.SpinStagger);

                    spins.Add(slotMachines[index].Spin(winSlots[index], DefineSecondarySlotData, ConfigureSlot, extraData));
                }

                await UniTask.WhenAll(spins);

                if (IsCurrentRun(spinRunId) == true)
                {
                    await RevealWinners(slotMachines, skins, spinRunId);
                }
            }
            catch (Exception exception) when (exception is OperationCanceledException == false)
            {
                Debug.LogException(exception);
            }
            finally
            {
                if (IsCurrentRun(spinRunId) == true)
                {
                    _isSpinning = false;
                    Panel.SetSpinState(false);
                    RefreshAffordability();
                }
            }
        }

        private async UniTask RevealWinners(IReadOnlyList<HorizontalSlotMachine> slotMachines, IReadOnlyList<Skin> skins, int spinRunId)
        {
            await UniTask.Delay(TimeSpan.FromSeconds(_caseSpinConfig.RevealDelay), true);

            if (IsCurrentRun(spinRunId) == false)
            {
                return;
            }

            _skinRevealNotifier.Notify(skins);

            var sellPrices = new List<Money>(skins.Count);
            var revealSizes = new List<SlotRevealSize>(skins.Count);

            foreach (var skin in skins)
            {
                sellPrices.Add(_skinSellService.GetSellPrice(skin));
            }

            foreach (var slotMachine in slotMachines)
            {
                revealSizes.Add(slotMachine.RevealWinSlot());
            }

            await UniTask.Delay(TimeSpan.FromSeconds(_caseSpinConfig.DetailsDelay), true);

            if (IsCurrentRun(spinRunId) == false)
            {
                return;
            }

            _session = new SkinRevealSession(skins, sellPrices);

            var cards = new List<SkinCardData>(skins.Count);

            for (var index = 0; index < slotMachines.Count; index++)
            {
                var slot = (SkinSlot)slotMachines[index].WinSlot;
                var card = _skinCardDataFactory.Create(skins[index], sellPrices[index]);

                slot.ShowDetails(card, sellPrices[index], _skinsUIContextDataService.GetRarityTitle(card.Rarity), revealSizes[index]);
                slot.PlayLoudness(card.Loudness);
                slot.SellClicked += SlotSellClickHandle;

                _revealedSlots.Add(slot);
                cards.Add(card);
            }

            PlayBestEffects(cards);
            RefreshSellAll();

            await UniTask.Delay(TimeSpan.FromSeconds(_caseSpinConfig.InputUnlockDelay), true);
        }

        private void PlayBestEffects(IReadOnlyList<SkinCardData> cards)
        {
            var bestIndex = _session.GetBestIndex();
            var best = cards[bestIndex];

            if (best.Loudness != SkinCardLoudness.Loud)
            {
                return;
            }

            var bestSlot = _revealedSlots[bestIndex];
            var bestRect = (RectTransform)bestSlot.transform;

            bestSlot.PlayBestPunch();
            Panel.PlayRevealEffects(bestRect.TransformPoint(bestRect.rect.center), best.RarityVisual.RarityMainColor);
        }

        private void SlotSellClickHandle(SkinSlot slot)
        {
            var index = _revealedSlots.IndexOf(slot);

            if (_session.IsSold(index) == true)
            {
                return;
            }

            var skin = _session.GetSkin(index);

            if (_skinSellService.CanSell(skin) == false)
            {
                return;
            }

            var amount = _skinSellService.Sell(skin);

            _session.MarkSold(index, amount);
            slot.SetSold();

            RefreshSellAll();
        }

        private void SellAllClickHandle()
        {
            if (_session == null)
            {
                return;
            }

            foreach (var sale in _session.SellUnsold(_skinSellService))
            {
                _revealedSlots[sale.Index].SetSold();
            }

            RefreshSellAll();
        }

        private void RefreshSellAll()
        {
            if (_session.Count <= 1)
            {
                Panel.SetSellAll(false, default(Money));

                return;
            }

            var unsoldSkins = _session.GetUnsoldSkins();

            if (unsoldSkins.Count == 0)
            {
                Panel.ShowSellAllSold(_session.SoldTotal);

                return;
            }

            Panel.SetSellAll(true, _skinSellService.GetSellPrice(unsoldSkins));
        }

        private void ClearReveal()
        {
            foreach (var slot in _revealedSlots)
            {
                slot.SellClicked -= SlotSellClickHandle;
            }

            _revealedSlots.Clear();
            _session = null;

            Panel.SetSellAll(false, default(Money));
        }

        private bool IsCurrentRun(int spinRunId)
        {
            return _isPresenting == true && spinRunId == _spinRunId;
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
            Panel.SellAllClicked -= SellAllClickHandle;
            _wallet.Changed -= WalletChangeHandle;

            _isPresenting = false;
            _isSpinning = false;
            _spinRunId++;

            ClearReveal();
            ReleaseCaseIcons();

            Panel.StopSlotMachines();
        }
    }
}
