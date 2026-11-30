using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Features.Cases.Configs;
using Features.Cases.Data;
using Features.Cases.Services;
using Features.Cases.UI.Panels;
using Features.Inventory.Services;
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
using Object = UnityEngine.Object;

namespace Features.Cases.UI.Presenters
{
    public class CaseSpinSubPanelPresenter : PanelPresenter<CaseSpinSubPanel>, IPanelPresenterWithPayload<CaseId>
    {
        private readonly ICasesDatabaseService _casesDatabaseService;
        private readonly IUIPanelsService _panelsService;
        private readonly ISkinsDatabaseService _skinsDatabaseService;
        private readonly ISkinsUIContextDataService _skinsUIContextDataService;
        private readonly ISkinSellService _skinSellService;
        private readonly IWallet<Money> _wallet;
        private readonly ICaseOpeningService _caseOpeningService;
        private readonly IRandomSource _random;
        private readonly CaseSpinConfig _caseSpinConfig;
        private readonly CaseDropsResult _dropsResult = new CaseDropsResult();

        private CaseConfig _caseConfig;
        private bool _isPresenting;
        private bool _isSpinning;
        private int _spinRunId;
        private int _count;

        public CaseSpinSubPanelPresenter(ICasesDatabaseService casesDatabaseService, IUIPanelsService panelsService, ISkinsDatabaseService skinsDatabaseService, ISkinsUIContextDataService skinsUIContextDataService, ISkinSellService skinSellService, IWallet<Money> wallet, ICaseOpeningService caseOpeningService, IRandomSource random, CaseSpinConfig caseSpinConfig)
        {
            _casesDatabaseService = casesDatabaseService;
            _panelsService = panelsService;
            _skinsDatabaseService = skinsDatabaseService;
            _skinsUIContextDataService = skinsUIContextDataService;
            _skinSellService = skinSellService;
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
            Panel.DropSellClicked += DropSellClickHandle;
            Panel.SellAllClicked += SellAllClickHandle;
            _wallet.Changed += WalletChangeHandle;

            _isPresenting = true;
            _isSpinning = false;

            Panel.SetCaseView(_caseConfig.Name);
            Panel.SetCaseContents(CreateCaseContents());
            Panel.SetCountOptions(_caseSpinConfig.MinCount, _caseSpinConfig.MaxCount);
            Panel.SetSpinState(false);

            ApplyCount(_count);
        }

        public void SetPayload(CaseId payload)
        {
            _caseConfig = _casesDatabaseService.GetCaseById(payload);
        }

        private IReadOnlyList<CaseContentItemView.Data> CreateCaseContents()
        {
            var skinConfigs = _caseConfig.SkinsMapEntries.Entries
                .Select(entry => _skinsDatabaseService.GetSkinConfigById(entry.Key.Id))
                .Distinct()
                .OrderByDescending(skinConfig => skinConfig.Rarity)
                .ThenBy(skinConfig => skinConfig.Name);

            var items = new List<CaseContentItemView.Data>();

            foreach (var skinConfig in skinConfigs)
            {
                var rarityVisual = _skinsUIContextDataService.GetRarityVisual(skinConfig.Rarity);

                items.Add(new CaseContentItemView.Data()
                {
                    Name = skinConfig.Name,
                    Icon = (Sprite)skinConfig.ContextData.SpriteSource.Asset,
                    RarityColor = rarityVisual.RarityMainColor,
                });
            }

            return items;
        }

        private void ApplyCount(int count)
        {
            _count = Mathf.Clamp(count, _caseSpinConfig.MinCount, _caseSpinConfig.MaxCount);

            Panel.SetSelectedCount(_count);
            Panel.SetSpinPrice(_caseOpeningService.GetTotalPrice(_caseConfig.Id, _count).ToUnits());
            Panel.PrepareSlotMachines(_count);
            ClearDrops();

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
            Panel.StopSlotMachines();
            ClearDrops();

            _panelsService.Close(Panel.GetType());
        }

        private void SpinClickHandle()
        {
            if (_isSpinning == true || CanSpinCase() == false)
            {
                return;
            }

            var count = _count;

            if (_caseOpeningService.TryOpen(_caseConfig.Id, count, out var skins) == false)
            {
                return;
            }

            var winSlots = new List<SlotData>(count);
            var rewards = new List<DropResultCard.Data>(count);

            foreach (var skin in skins)
            {
                winSlots.Add(new SlotData(skin.ConfigId));
                rewards.Add(CreateRewardData(skin));
            }

            _isSpinning = true;
            Panel.SetSpinState(true);

            var slotMachines = Panel.PrepareSlotMachines(count);
            Panel.SetRewards(rewards);

            _dropsResult.Start(skins);
            RefreshDropsTotal();

            _spinRunId++;
            RunSpins(slotMachines, winSlots, _spinRunId).Forget();
        }

        private async UniTaskVoid RunSpins(IReadOnlyList<HorizontalSlotMachine> slotMachines, IReadOnlyList<SlotData> winSlots, int spinRunId)
        {
            var isMultiple = slotMachines.Count > 1;
            var spins = new List<UniTask>(slotMachines.Count);

            try
            {
                for (var index = 0; index < slotMachines.Count; index++)
                {
                    var extraData = new HorizontalSlotMachine.ExtraData(index * _caseSpinConfig.SpinStagger, isMultiple);

                    spins.Add(slotMachines[index].Spin(winSlots[index], DefineSecondarySlotData, CreateSlot, extraData));
                }

                await UniTask.WhenAll(spins);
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
        }

        private void DropSellClickHandle(int index)
        {
            var amount = _skinSellService.Sell(_dropsResult.GetSkin(index));

            _dropsResult.MarkSold(index, amount);
            ShowDropSold(index, amount);

            if (amount > default(Money))
            {
                Panel.PlayDropSoldFeedback(index);
            }

            RefreshDropsTotal();
        }

        private void SellAllClickHandle()
        {
            var unsoldIndices = _dropsResult.GetUnsoldIndices();
            var unsoldSkins = _dropsResult.GetUnsoldSkins();
            var amounts = new List<Money>(unsoldSkins.Count);

            foreach (var skin in unsoldSkins)
            {
                amounts.Add(_skinSellService.CanSell(skin) == true ? _skinSellService.GetSellPrice(skin) : default(Money));
            }

            var amount = _skinSellService.SellAll(unsoldSkins);

            for (var index = 0; index < unsoldIndices.Count; index++)
            {
                _dropsResult.MarkSold(unsoldIndices[index], amounts[index]);
                ShowDropSold(unsoldIndices[index], amounts[index]);
            }

            if (amount > default(Money))
            {
                Panel.PlaySellAllFeedback();
            }

            RefreshDropsTotal();
        }

        private void ShowDropSold(int index, Money amount)
        {
            if (amount > default(Money))
            {
                Panel.MarkDropSold(index, amount.ToUnits());
            }
            else
            {
                Panel.MarkDropUnavailable(index);
            }
        }

        private void RefreshDropsTotal()
        {
            var unsoldSkins = _dropsResult.GetUnsoldSkins();

            Panel.SetDropsTotal(unsoldSkins.Count, _skinSellService.GetSellPrice(unsoldSkins).ToUnits(), _dropsResult.SoldTotal.ToUnits());
        }

        private void ClearDrops()
        {
            _dropsResult.Clear();
        }

        private DropResultCard.Data CreateRewardData(Skin skin)
        {
            var skinConfig = _skinsDatabaseService.GetSkinConfigById(skin.ConfigId);
            var rarityVisual = _skinsUIContextDataService.GetRarityVisual(skinConfig.Rarity);
            var wear = _skinsDatabaseService.GetSkinWear(skin);

            return new DropResultCard.Data()
            {
                WeaponName = skinConfig.WeaponName,
                SkinName = skinConfig.Name,
                WearName = _skinsUIContextDataService.GetWearName(wear),
                IsStatTrak = skin.IsStatTrak,
                IsSouvenir = skin.IsSouvenir,
                SellPrice = _skinSellService.GetSellPrice(skin).ToUnits(),
                RarityColor = rarityVisual.RarityMainColor,
            };
        }

        private bool CanSpinCase()
        {
            return _caseOpeningService.CanOpen(_caseConfig.Id, _count);
        }

        private SlotData DefineSecondarySlotData()
        {
            var skinConfig = _caseConfig.SkinsMapEntries.GetRandom(_random);

            return new SlotData(skinConfig.Id);
        }

        private Slot CreateSlot(Slot prefab, SlotData slotData, Transform viewport)
        {
            var skinId = slotData.ItemId;
            var skinConfig = _skinsDatabaseService.GetSkinConfigById(skinId);

            var slot = (SkinSlot)Object.Instantiate(prefab, viewport);

            var skinSprite = (Sprite)skinConfig.ContextData.SpriteSource.Asset;
            var rarityVisual = _skinsUIContextDataService.GetRarityVisual(skinConfig.Rarity);

            slot.SetData(skinSprite, rarityVisual);

            return slot;
        }

        protected override void StopPresentingInternal()
        {
            Panel.SpinClicked -= SpinClickHandle;
            Panel.BackClicked -= BackClickHandle;
            Panel.CountSelected -= CountSelectHandle;
            Panel.DropSellClicked -= DropSellClickHandle;
            Panel.SellAllClicked -= SellAllClickHandle;
            _wallet.Changed -= WalletChangeHandle;

            _isPresenting = false;
            _isSpinning = false;

            Panel.StopSlotMachines();
            ClearDrops();
        }
    }
}
