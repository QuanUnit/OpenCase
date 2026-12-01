using Features.Inventory.Data;
using Features.Inventory.UI.Panels;
using Features.Skins.Configs;
using Features.Skins.Data;
using Features.Skins.Services;
using Shared.ContentLoading;

namespace Features.Inventory.Services
{
    public class SkinCardDataFactory : ISkinCardDataFactory
    {
        private readonly ISkinsDatabaseService _skinsDatabaseService;
        private readonly ISkinsUIContextDataService _skinsUIContextDataService;
        private readonly ISkinSellService _skinSellService;
        private readonly IContentLoader _contentLoader;

        public SkinCardDataFactory(ISkinsDatabaseService skinsDatabaseService, ISkinsUIContextDataService skinsUIContextDataService, ISkinSellService skinSellService, IContentLoader contentLoader)
        {
            _skinsDatabaseService = skinsDatabaseService;
            _skinsUIContextDataService = skinsUIContextDataService;
            _skinSellService = skinSellService;
            _contentLoader = contentLoader;
        }

        public SkinPresentation CreatePresentation(Skin skin)
        {
            var config = _skinsDatabaseService.GetSkinConfigById(skin.ConfigId);
            var wear = _skinsDatabaseService.GetSkinWear(skin);
            var rarityVisual = _skinsUIContextDataService.GetRarityVisual(config.Rarity);

            return new SkinPresentation(
                config,
                config.Name,
                config.WeaponName,
                _skinsUIContextDataService.GetWearName(wear),
                rarityVisual,
                _skinSellService.GetSellPrice(skin),
                skin.IsStatTrak,
                skin.IsSouvenir);
        }

        public SkinPresentation CreatePresentation(SkinConfig config)
        {
            var rarityVisual = _skinsUIContextDataService.GetRarityVisual(config.Rarity);

            return new SkinPresentation(config, config.Name, config.WeaponName, string.Empty, rarityVisual, default, false, false);
        }

        public ContentImageSource CreateIconSource(SkinConfig config)
        {
            return new ContentImageSource(_contentLoader, config.ContextData.SpriteSource);
        }

        public SkinView.Data CreateCardData(Skin skin)
        {
            var presentation = CreatePresentation(skin);

            return new SkinView.Data()
            {
                Icon = CreateIconSource(presentation.Config),
                Name = presentation.Name,
                Price = presentation.SellPrice.ToUnits(),
                RarityColor = presentation.RarityColor,
                IsStatTrak = presentation.IsStatTrak,
                IsSouvenir = presentation.IsSouvenir,
            };
        }

        public SkinPickerEntry CreateEntry(Skin skin)
        {
            var presentation = CreatePresentation(skin);

            return new SkinPickerEntry(skin, presentation.Config.Rarity, presentation.SellPrice);
        }
    }
}
