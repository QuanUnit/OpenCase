using System.Collections.Generic;
using Features.Inventory.Configs;
using Features.Inventory.Data;
using Features.Inventory.Services;
using Features.Inventory.UI.Panels;
using Features.Skins.Data;
using QCore.UISystem.Presenters;
using QCore.UISystem.Services;
using Shared.Economy;

namespace Features.Inventory.UI.Presenters
{
    public class SkinRevealPanelPresenter : PanelPresenter<SkinRevealPanel>, IPanelPresenterWithPayload<SkinRevealRequest>
    {
        private const string UpgradeTitle = "UPGRADED";
        private const string ContractTitle = "CONTRACT";

        private readonly ISkinCardDataFactory _skinCardDataFactory;
        private readonly ISkinSellService _skinSellService;
        private readonly IUIPanelsService _uiPanelsService;
        private readonly ISkinRevealNotifier _skinRevealNotifier;
        private readonly SkinRevealConfig _config;

        private SkinRevealRequest _request;
        private SkinRevealSession _session;

        public SkinRevealPanelPresenter(ISkinCardDataFactory skinCardDataFactory, ISkinSellService skinSellService, IUIPanelsService uiPanelsService, ISkinRevealNotifier skinRevealNotifier, SkinRevealConfig config)
        {
            _skinCardDataFactory = skinCardDataFactory;
            _skinSellService = skinSellService;
            _uiPanelsService = uiPanelsService;
            _skinRevealNotifier = skinRevealNotifier;
            _config = config;
        }

        public void SetPayload(SkinRevealRequest payload)
        {
            _request = payload;
        }

        protected override void StartPresentingInternal()
        {
            var sellPrices = new List<Money>();

            foreach (var skin in _request.Skins)
            {
                sellPrices.Add(_skinSellService.GetSellPrice(skin));
            }

            _session = new SkinRevealSession(_request.Skins, sellPrices);

            Panel.SellClicked += SellClickHandle;
            Panel.SellAllClicked += SellAllClickHandle;
            Panel.KeepClicked += KeepClickHandle;

            var cards = new List<SkinCardData>();

            foreach (var skin in _request.Skins)
            {
                cards.Add(_skinCardDataFactory.Create(skin));
            }

            var bestIndex = _session.GetBestIndex();
            var best = cards[bestIndex];

            Panel.Present(_config, cards, bestIndex, BuildTitle(), best.RarityVisual.RarityMainColor);

            RefreshSellAll();

            _skinRevealNotifier.Notify(_request.Skins);
        }

        protected override void StopPresentingInternal()
        {
            Panel.SellClicked -= SellClickHandle;
            Panel.SellAllClicked -= SellAllClickHandle;
            Panel.KeepClicked -= KeepClickHandle;
        }

        private string BuildTitle()
        {
            return _request.Kind == SkinRevealKind.Upgrade ? UpgradeTitle : ContractTitle;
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
            var isVisible = _session.Count > 1 && unsoldSkins.Count > 0;

            Panel.SetSellAll(isVisible, isVisible == true ? _skinSellService.GetSellPrice(unsoldSkins).ToUnits() : 0f);
        }
    }
}
