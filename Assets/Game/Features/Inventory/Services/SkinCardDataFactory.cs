using Features.Inventory.Data;
using Features.Inventory.UI.Panels;
using Features.Skins.Data;
using Features.Skins.Services;
using UnityEngine;

namespace Features.Inventory.Services
{
    public class SkinCardDataFactory : ISkinCardDataFactory
    {
        private readonly ISkinsDatabaseService _skinsDatabaseService;
        private readonly ISkinsUIContextDataService _skinsUIContextDataService;
        private readonly ISkinSellService _skinSellService;

        public SkinCardDataFactory(ISkinsDatabaseService skinsDatabaseService, ISkinsUIContextDataService skinsUIContextDataService, ISkinSellService skinSellService)
        {
            _skinsDatabaseService = skinsDatabaseService;
            _skinsUIContextDataService = skinsUIContextDataService;
            _skinSellService = skinSellService;
        }

        public SkinView.Data CreateCardData(Skin skin)
        {
            var skinConfig = _skinsDatabaseService.GetSkinConfigById(skin.ConfigId);
            var rarityVisual = _skinsUIContextDataService.GetRarityVisual(skinConfig.Rarity);

            return new SkinView.Data()
            {
                Icon = (Sprite)skinConfig.ContextData.SpriteSource.Asset,
                Name = skinConfig.Name,
                Price = _skinSellService.GetSellPrice(skin).ToUnits(),
                RarityColor = rarityVisual.RarityMainColor,
                IsStatTrak = skin.IsStatTrak,
                IsSouvenir = skin.IsSouvenir,
            };
        }

        public SkinPickerEntry CreateEntry(Skin skin)
        {
            var rarity = _skinsDatabaseService.GetSkinRarity(skin);
            var price = _skinSellService.GetSellPrice(skin);

            return new SkinPickerEntry(skin, rarity, price);
        }
    }
}
