using System;
using System.Collections.Generic;
using Features.Inventory.Configs;
using Features.Inventory.Data;
using Features.Inventory.Services;
using Features.Inventory.UI.Panels;
using Features.Skins.Data;
using Features.Skins.Services;
using QCore.UISystem.Presenters;
using QCore.UISystem.Services;
using Shared.Economy;
using Shared.Lifecycle;

namespace Features.Inventory.UI.Presenters
{
    public class SkinRevealPanelPresenter : PanelPresenter<SkinRevealPanel>, IPanelPresenterWithPayload<SkinRevealRequest>
    {
        private readonly ISkinCardDataFactory _skinCardDataFactory;
        private readonly ISkinSellService _skinSellService;
        private readonly IUIPanelsService _uiPanelsService;
        private readonly ISkinRevealNotifier _skinRevealNotifier;
        private readonly ISkinsUIContextDataService _skinsUIContextDataService;
        private readonly SkinRevealConfig _config;
        private readonly IRevealGate _revealGate;

        private SkinRevealRequest _request;
        private SkinRevealSession _session;
        private bool _isNotified;
        private IDisposable _revealHold;

        public SkinRevealPanelPresenter(ISkinCardDataFactory skinCardDataFactory, ISkinSellService skinSellService, IUIPanelsService uiPanelsService, ISkinRevealNotifier skinRevealNotifier, ISkinsUIContextDataService skinsUIContextDataService, SkinRevealConfig config, IRevealGate revealGate)
        {
            _skinCardDataFactory = skinCardDataFactory;
            _skinSellService = skinSellService;
            _uiPanelsService = uiPanelsService;
            _skinRevealNotifier = skinRevealNotifier;
            _skinsUIContextDataService = skinsUIContextDataService;
            _config = config;
            _revealGate = revealGate;
        }

        public void SetPayload(SkinRevealRequest payload)
        {
            _request = payload;
        }

        protected override void StartPresentingInternal()
        {
            _revealHold = _revealGate.Hold();

            var sellPrices = new List<Money>();

            foreach (var skin in _request.Skins)
            {
                sellPrices.Add(_skinSellService.GetSellPrice(skin));
            }

            _session = new SkinRevealSession(_request.Skins, sellPrices);

            Panel.SellClicked += SellClickHandle;
            Panel.SellAllClicked += SellAllClickHandle;
            Panel.KeepClicked += KeepClickHandle;
            Panel.BestRevealed += BestRevealHandle;

            var cards = new List<SkinCardData>();

            foreach (var skin in _request.Skins)
            {
                cards.Add(_skinCardDataFactory.Create(skin));
            }

            var bestIndex = _session.GetBestIndex();
            var best = cards[bestIndex];

            var value = new SkinRevealValue(_request.Inputs.Count, _skinSellService.GetSellPrice(_request.Inputs) + _request.Extra, _skinSellService.GetSellPrice(_request.Skins));
            var formatter = new SkinRevealValueFormatter(_config.InputCountFormat, _config.GainFormat, _config.LossFormat);
            var title = _skinsUIContextDataService.GetRarityTitle(best.Rarity);

            _isNotified = false;

            Panel.Present(_config, cards, bestIndex, _config.GetCaption(_request.Kind), title, best.RarityVisual.RarityMainColor, value, formatter);

            RefreshSellAll();
        }

        protected override void StopPresentingInternal()
        {
            Panel.SellClicked -= SellClickHandle;
            Panel.SellAllClicked -= SellAllClickHandle;
            Panel.KeepClicked -= KeepClickHandle;
            Panel.BestRevealed -= BestRevealHandle;

            NotifyRevealed();
            _revealHold.Dispose();
        }

        private void BestRevealHandle()
        {
            NotifyRevealed();
        }

        private void NotifyRevealed()
        {
            if (_isNotified == true)
            {
                return;
            }

            _isNotified = true;
            _skinRevealNotifier.Notify(_request.Skins);
        }

        private void SellClickHandle(int index)
        {
            if (_session.IsSold(index) == true)
            {
                return;
            }

            var amount = _skinSellService.Sell(_session.GetSkin(index));

            _session.MarkSold(index, amount);
            Panel.MarkSold(index, amount);

            RefreshSellAll();
        }

        private void SellAllClickHandle()
        {
            var sales = _session.SellUnsold(_skinSellService);
            var total = default(Money);

            foreach (var sale in sales)
            {
                Panel.MarkSold(sale.Index, sale.Amount);
                total += sale.Amount;
            }

            RefreshSellAll();

            if (total > default(Money))
            {
                Panel.ShowSellAllResult(total.ToUnits());
            }
        }

        private void KeepClickHandle()
        {
            _uiPanelsService.Close<SkinRevealPanel>();
        }

        private void RefreshSellAll()
        {
            var unsoldSkins = _session.GetUnsoldSkins();
            var isVisible = unsoldSkins.Count > 0;

            Panel.SetSellAll(isVisible, isVisible == true ? _skinSellService.GetSellPrice(unsoldSkins).ToUnits() : 0f);
        }
    }
}
