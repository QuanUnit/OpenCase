using Features.Inventory.UI.Panels;
using Features.Skins.Data;
using QCore.UISystem.Panels;
using QCore.UISystem.Presenters;
using QCore.UISystem.Services;
using Features.Inventory.Services;
using Features.Skins.Services;
using Features.Skins.Configs;
using UnityEngine;

namespace Features.Inventory.UI.Presenters
{
    public class SkinDetailsPopupPresenter : PanelPresenter<SkinDetailsPopup>, IPanelPresenterWithPayload<SkinInstanceId>
    {
        private readonly IInventoryService _inventoryService;
        private readonly ISkinCardDataFactory _skinCardDataFactory;
        private readonly IUIPanelsService _uiPanelsService;
        private readonly ISkinSellService _skinSellService;
        
        private Skin _skin;

        public SkinDetailsPopupPresenter(IInventoryService inventoryService, ISkinCardDataFactory skinCardDataFactory, IUIPanelsService uiPanelsService, ISkinSellService skinSellService)
        {
            _inventoryService = inventoryService;
            _skinCardDataFactory = skinCardDataFactory;
            _uiPanelsService = uiPanelsService;
            _skinSellService = skinSellService;
        }
        
        public void SetPayload(SkinInstanceId payload)
        {
            _skin = _inventoryService.Get(payload);
        }
        
        protected override void StartPresentingInternal()
        {
            var presentation = _skinCardDataFactory.CreatePresentation(_skin);

            Panel.CloseClicked += CloseClickHandle;
            Panel.SellClicked += SellClicked;
            
            Panel.SetView(new SkinDetailsPopup.Data()
            {
                Price = presentation.SellPrice.ToUnits(),
                RarityColor = presentation.RarityColor,
                SkinIcon = (Sprite)presentation.Config.ContextData.SpriteSource.Asset,
                SkinName = presentation.Name,
                FloatValue = _skin.FloatValue,
            });
        }

        private void CloseClickHandle()
        {
            _uiPanelsService.Close<SkinDetailsPopup>();
        }
        
        private void SellClicked()
        {
            _uiPanelsService.Close<SkinDetailsPopup>();

            _skinSellService.Sell(_skin);
        }

        protected override void StopPresentingInternal()
        {
            Panel.CloseClicked -= CloseClickHandle;
            Panel.SellClicked -= SellClicked;
        }
    }
}