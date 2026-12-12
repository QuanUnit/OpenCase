using System.Collections.Generic;
using Features.Inventory.Configs;
using Features.Inventory.Data;
using Features.Inventory.Services;
using Features.Inventory.UI.Panels;
using Features.Skins.Data;
using Features.Skins.Services;
using Features.Wallet.Services;
using QCore.UISystem.Presenters;
using QCore.UISystem.Services;
using Shared.Economy;

namespace Features.Inventory.UI.Presenters
{
    public class SkinRevealPanelPresenter : PanelPresenter<SkinRevealPanel>, IPanelPresenterWithPayload<SkinRevealRequest>
    {
        private const string UpgradeTitle = "UPGRADED";
        private const string ContractTitle = "CONTRACT";
        private const string CaseDropTitleFormat = "{0} DROP";

        private readonly ISkinCardDataFactory _skinCardDataFactory;
        private readonly ISkinSellService _skinSellService;
        private readonly ISkinsUIContextDataService _skinsUIContextDataService;
        private readonly IUIPanelsService _uiPanelsService;
        private readonly IWallet<Money> _wallet;
        private readonly ISkinRevealNotifier _skinRevealNotifier;
        private readonly SkinRevealConfig _config;

        private SkinRevealRequest _request;
        private SkinRevealSession _session;
        private bool _isRepeating;

        public SkinRevealPanelPresenter(ISkinCardDataFactory skinCardDataFactory, ISkinSellService skinSellService, ISkinsUIContextDataService skinsUIContextDataService, IUIPanelsService uiPanelsService, IWallet<Money> wallet, ISkinRevealNotifier skinRevealNotifier, SkinRevealConfig config)
        {
            _skinCardDataFactory = skinCardDataFactory;
            _skinSellService = skinSellService;
            _skinsUIContextDataService = skinsUIContextDataService;
            _uiPanelsService = uiPanelsService;
            _wallet = wallet;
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
            _isRepeating = false;

            Panel.SellClicked += SellClickHandle;
            Panel.SellAllClicked += SellAllClickHandle;
            Panel.KeepClicked += KeepClickHandle;
            Panel.RepeatClicked += RepeatClickHandle;
            _wallet.Changed += WalletChangeHandle;

            var cards = new List<SkinCardData>();

            foreach (var skin in _request.Skins)
            {
                cards.Add(_skinCardDataFactory.Create(skin));
            }

            var bestIndex = _session.GetBestIndex();
            var best = cards[bestIndex];

            Panel.Present(_config, cards, bestIndex, BuildTitle(best.Rarity), best.RarityVisual.RarityMainColor);

            RefreshSellAll();
            RefreshRepeat();

            _skinRevealNotifier.Notify(_request.Skins);
        }

        protected override void StopPresentingInternal()
        {
            Panel.SellClicked -= SellClickHandle;
            Panel.SellAllClicked -= SellAllClickHandle;
            Panel.KeepClicked -= KeepClickHandle;
            Panel.RepeatClicked -= RepeatClickHandle;
            _wallet.Changed -= WalletChangeHandle;
        }

        private string BuildTitle(Rarity rarity)
        {
            switch (_request.Kind)
            {
                case SkinRevealKind.Upgrade:
                    return UpgradeTitle;
                case SkinRevealKind.Contract:
                    return ContractTitle;
                default:
                    return string.Format(CaseDropTitleFormat, _skinsUIContextDataService.GetRarityTitle(rarity));
            }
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
            var unsoldIndices = _session.GetUnsoldIndices();
            var unsoldSkins = _session.GetUnsoldSkins();
            var amounts = new List<Money>(unsoldSkins.Count);

            foreach (var skin in unsoldSkins)
            {
                amounts.Add(_skinSellService.CanSell(skin) == true ? _skinSellService.GetSellPrice(skin) : default(Money));
            }

            var total = _skinSellService.SellAll(unsoldSkins);

            for (var index = 0; index < unsoldIndices.Count; index++)
            {
                _session.MarkSold(unsoldIndices[index], amounts[index]);
                Panel.MarkSold(unsoldIndices[index], amounts[index]);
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

        private void RepeatClickHandle()
        {
            if (_isRepeating == true || _request.Repeat.CanRepeat() == false)
            {
                return;
            }

            _isRepeating = true;

            _uiPanelsService.Close<SkinRevealPanel>(false);
            _request.Repeat.Repeat();
        }

        private void WalletChangeHandle(IWallet<Money> sender, Money delta, Money current)
        {
            RefreshRepeat();
        }

        private void RefreshSellAll()
        {
            var unsoldSkins = _session.GetUnsoldSkins();
            var isVisible = _session.Count > 1 && unsoldSkins.Count > 0;

            Panel.SetSellAll(isVisible, isVisible == true ? _skinSellService.GetSellPrice(unsoldSkins).ToUnits() : 0f);
        }

        private void RefreshRepeat()
        {
            if (_request.Repeat == null)
            {
                Panel.SetRepeat(false, 0f, false);

                return;
            }

            Panel.SetRepeat(true, _request.Repeat.Price.ToUnits(), _request.Repeat.CanRepeat());
        }
    }
}
