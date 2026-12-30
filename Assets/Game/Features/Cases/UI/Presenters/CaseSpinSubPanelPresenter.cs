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
using Shared.Lifecycle;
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
        private readonly IRevealGate _revealGate;
        private readonly IFreeCaseOpeningsService _freeCaseOpeningsService;

        private readonly List<SkinSlot> _revealedSlots = new List<SkinSlot>();
        private readonly List<SlotRevealSize> _revealSizes = new List<SlotRevealSize>();
        private readonly List<ContentHandle<Sprite>> _iconHandles = new List<ContentHandle<Sprite>>();

        private CaseConfig _caseConfig;
        private SkinRevealSession _session;
        private IReadOnlyList<HorizontalSlotMachine> _slotMachines;
        private ReelsPhase _reelsPhase;
        private IDisposable _revealHold;
        private bool _isPresenting;
        private bool _isSpinning;
        private bool _isReelsResizePending;
        private int _spinRunId;
        private int _selectedCount;
        private CaseSpinOffer _offer;

        public CaseSpinSubPanelPresenter(ICasesDatabaseService casesDatabaseService, IUIPanelsService panelsService, ISkinsDatabaseService skinsDatabaseService, ISkinCardDataFactory skinCardDataFactory, IWallet<Money> wallet, ICaseOpeningService caseOpeningService, IRandomSource random, CaseSpinConfig caseSpinConfig, IContentLoader contentLoader, ISkinSellService skinSellService, ISkinRevealNotifier skinRevealNotifier, ISkinsUIContextDataService skinsUIContextDataService, IRevealGate revealGate, IFreeCaseOpeningsService freeCaseOpeningsService)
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
            _revealGate = revealGate;
            _freeCaseOpeningsService = freeCaseOpeningsService;
            _selectedCount = caseSpinConfig.MinCount;
        }

        protected override void StartPresentingInternal()
        {
            Panel.SpinClicked += SpinClickHandle;
            Panel.BackClicked += BackClickHandle;
            Panel.CountSelected += CountSelectHandle;
            Panel.SellAllClicked += SellAllClickHandle;
            Panel.LayoutRefreshed += LayoutRefreshHandle;
            _wallet.Changed += WalletChangeHandle;
            _freeCaseOpeningsService.Changed += FreeOpeningsChangeHandle;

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

            ApplyCount(_selectedCount);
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
            _selectedCount = count;

            ClearReveal();
            RefreshOffer();

            _slotMachines = Panel.PrepareSlotMachines(_offer.Count, DefineSecondarySlotData, ConfigureSlot);
        }

        private void RefreshOffer()
        {
            var freeCount = _freeCaseOpeningsService.GetCount(_caseConfig.Id);

            _offer = CaseSpinOffers.Create(freeCount, _selectedCount, _caseSpinConfig.MinCount, _caseSpinConfig.MaxCount);

            Panel.SetCountLimit(_offer.MaxCount);
            Panel.SetSelectedCount(_offer.Count);
            Panel.SetSpinPrice(_caseOpeningService.GetTotalPrice(_caseConfig.Id, _offer.Count).ToUnits());
            Panel.SetFreeOpens(freeCount);
            Panel.SetSpinAffordable(CanSpinCase());
        }

        private void RefreshOfferWhenIdle()
        {
            if (_isSpinning == true)
            {
                return;
            }

            RefreshOffer();

            if (_reelsPhase == ReelsPhase.Idle && _slotMachines.Count != _offer.Count)
            {
                _slotMachines = Panel.PrepareSlotMachines(_offer.Count, DefineSecondarySlotData, ConfigureSlot);
            }
        }

        private void CountSelectHandle(int count)
        {
            if (_isSpinning == true || count == _offer.Count || count > _offer.MaxCount)
            {
                return;
            }

            ApplyCount(count);
        }

        private void WalletChangeHandle(IWallet<Money> sender, Money delta, Money current)
        {
            RefreshOfferWhenIdle();
        }

        private void FreeOpeningsChangeHandle()
        {
            RefreshOfferWhenIdle();
        }

        private void BackClickHandle()
        {
            _isSpinning = false;
            _spinRunId++;
            ClearReveal();
            Panel.StopSlotMachines();
            _revealHold?.Dispose();

            _panelsService.Close(Panel.GetType());
        }

        private void SpinClickHandle()
        {
            if (_isPresenting == false || _isSpinning == true || CanSpinCase() == false)
            {
                return;
            }

            var count = _offer.Count;
            var isFree = _offer.IsFree;
            var isRevealed = _session != null;

            _isSpinning = true;
            _revealHold = _revealGate.Hold();

            if (TryOpen(count, isFree, out var skins) == false)
            {
                _isSpinning = false;
                _revealHold.Dispose();
                RefreshOffer();

                return;
            }

            var winSlots = new List<SlotData>(count);

            foreach (var skin in skins)
            {
                winSlots.Add(new SlotData(skin.ConfigId));
            }

            _spinRunId++;
            ClearReveal();
            _reelsPhase = ReelsPhase.Clearing;
            Panel.SetSpinState(true);
            Panel.ScrollToSlotMachines();

            RunSpins(count, winSlots, skins, isRevealed, isFree, _spinRunId, _revealHold).Forget();
        }

        private bool TryOpen(int count, bool isFree, out IReadOnlyList<Skin> skins)
        {
            if (isFree == true)
            {
                return _caseOpeningService.TryOpenFree(_caseConfig.Id, count, out skins);
            }

            return _caseOpeningService.TryOpen(_caseConfig.Id, count, out skins);
        }

        private async UniTaskVoid RunSpins(int count, IReadOnlyList<SlotData> winSlots, IReadOnlyList<Skin> skins, bool isRevealed, bool isFree, int spinRunId, IDisposable revealHold)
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

                _slotMachines = Panel.PrepareSlotMachines(count, DefineSecondarySlotData, ConfigureSlot);
                _reelsPhase = ReelsPhase.Spinning;

                var spins = new List<UniTask>(_slotMachines.Count);

                Panel.ShowSlotMachines();
                Panel.PlayCaseIconPunch();

                for (var index = 0; index < _slotMachines.Count; index++)
                {
                    var extraData = new HorizontalSlotMachine.ExtraData(index * _caseSpinConfig.SpinStagger);

                    spins.Add(_slotMachines[index].Spin(winSlots[index], DefineSecondarySlotData, ConfigureSlot, extraData));
                }

                await UniTask.WhenAll(spins);

                if (IsCurrentRun(spinRunId) == true)
                {
                    await RevealWinners(skins, spinRunId);
                }

                if (IsCurrentRun(spinRunId) == true && isFree == true)
                {
                    await LockAfterLastFreeOpening();
                }
            }
            catch (Exception exception) when (exception is OperationCanceledException == false)
            {
                Debug.LogException(exception);
            }
            finally
            {
                revealHold.Dispose();

                if (IsCurrentRun(spinRunId) == true)
                {
                    _isSpinning = false;
                    Panel.SetSpinState(false);
                    RefreshOffer();
                }
            }
        }

        private async UniTask LockAfterLastFreeOpening()
        {
            RefreshOffer();

            if (_offer.IsFree == true)
            {
                return;
            }

            await UniTask.Delay(TimeSpan.FromSeconds(_caseSpinConfig.FreeEndLockDuration), true);
        }

        private async UniTask RevealWinners(IReadOnlyList<Skin> skins, int spinRunId)
        {
            await UniTask.Delay(TimeSpan.FromSeconds(_caseSpinConfig.RevealDelay), true);

            if (IsCurrentRun(spinRunId) == false)
            {
                return;
            }

            _skinRevealNotifier.Notify(skins);

            var sellPrices = new List<Money>(skins.Count);

            foreach (var skin in skins)
            {
                sellPrices.Add(_skinSellService.GetSellPrice(skin));
            }

            if (_isReelsResizePending == true)
            {
                CompleteSpins();
            }

            var revealMode = Panel.GetRevealMode();

            foreach (var slotMachine in _slotMachines)
            {
                _revealSizes.Add(slotMachine.RevealWinSlot(revealMode));
            }

            _reelsPhase = ReelsPhase.Revealed;

            await UniTask.Delay(TimeSpan.FromSeconds(_caseSpinConfig.DetailsDelay), true);

            if (IsCurrentRun(spinRunId) == false)
            {
                return;
            }

            _session = new SkinRevealSession(skins, sellPrices);

            var cards = new List<SkinCardData>(skins.Count);

            for (var index = 0; index < _slotMachines.Count; index++)
            {
                var slot = (SkinSlot)_slotMachines[index].WinSlot;
                var card = _skinCardDataFactory.Create(skins[index], sellPrices[index]);

                slot.ShowDetails(card, sellPrices[index], _skinsUIContextDataService.GetRarityTitle(card.Rarity), _revealSizes[index]);
                slot.PlayLoudness(card.Loudness);
                slot.SellClicked += SlotSellClickHandle;

                _revealedSlots.Add(slot);
                cards.Add(card);
            }

            PlayBestEffects(cards);
            RefreshSellAll();

            await UniTask.Delay(TimeSpan.FromSeconds(_caseSpinConfig.InputUnlockDelay), true);
        }

        private void LayoutRefreshHandle(bool isOrientationChanged)
        {
            switch (_reelsPhase)
            {
                case ReelsPhase.Idle:
                    RelayoutIdleReels();
                    return;
                case ReelsPhase.Spinning when isOrientationChanged == false:
                    _isReelsResizePending = true;
                    return;
                case ReelsPhase.Spinning:
                    CompleteSpins();
                    break;
                case ReelsPhase.Clearing:
                    Panel.RefreshSlotMachinesSize();
                    break;
                case ReelsPhase.Revealed:
                    RelayoutRevealedReels();
                    break;
            }

            if (isOrientationChanged == true)
            {
                Panel.ScrollToSlotMachines();
            }
        }

        private void RelayoutIdleReels()
        {
            _slotMachines = Panel.PrepareSlotMachines(_offer.Count, DefineSecondarySlotData, ConfigureSlot);

            foreach (var slotMachine in _slotMachines)
            {
                slotMachine.RelayoutIdle();
            }
        }

        private void CompleteSpins()
        {
            _isReelsResizePending = false;
            Panel.RefreshSlotMachinesSize();

            foreach (var slotMachine in _slotMachines)
            {
                slotMachine.CompleteSpin();
            }
        }

        private void RelayoutRevealedReels()
        {
            Panel.RefreshSlotMachinesSize();

            var revealMode = Panel.GetRevealMode();

            for (var index = 0; index < _slotMachines.Count; index++)
            {
                _revealSizes[index] = _slotMachines[index].RelayoutRevealed(revealMode);
            }

            for (var index = 0; index < _revealedSlots.Count; index++)
            {
                _revealedSlots[index].ApplyRevealSize(_revealSizes[index]);
            }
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
            _revealSizes.Clear();
            _session = null;
            _reelsPhase = ReelsPhase.Idle;
            _isReelsResizePending = false;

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

            return _offer.IsFree == true || _caseOpeningService.CanOpen(_caseConfig.Id, _offer.Count);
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
            Panel.LayoutRefreshed -= LayoutRefreshHandle;
            _wallet.Changed -= WalletChangeHandle;
            _freeCaseOpeningsService.Changed -= FreeOpeningsChangeHandle;

            _isPresenting = false;
            _isSpinning = false;
            _spinRunId++;

            ClearReveal();
            ReleaseCaseIcons();

            Panel.StopSlotMachines();
            _revealHold?.Dispose();
        }

        private enum ReelsPhase
        {
            Idle,
            Clearing,
            Spinning,
            Revealed
        }
    }
}
