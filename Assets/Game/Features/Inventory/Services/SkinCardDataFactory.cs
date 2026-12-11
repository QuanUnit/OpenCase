using Features.Inventory.Data;
using Features.Skins.Configs;
using Features.Skins.Data;
using Features.Skins.Services;
using Shared.ContentLoading;
using Shared.Economy;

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

        public ContentImageSource CreateIconSource(SkinConfig config)
        {
            return new ContentImageSource(_contentLoader, config.ContextData.SpriteSource);
        }

        public SkinPickerEntry CreateEntry(Skin skin)
        {
            var config = _skinsDatabaseService.GetSkinConfigById(skin.ConfigId);

            return new SkinPickerEntry(skin, config.Rarity, _skinSellService.GetSellPrice(skin));
        }

        public SkinCardData Create(Skin skin)
        {
            var config = _skinsDatabaseService.GetSkinConfigById(skin.ConfigId);
            var wear = _skinsDatabaseService.GetSkinWear(skin);

            return new SkinCardData(
                config,
                CreateIconSource(config),
                config.WeaponName,
                config.Name,
                _skinsUIContextDataService.GetWearShortName(wear),
                _skinsUIContextDataService.GetWearName(wear),
                true,
                skin.FloatValue,
                config.Rarity,
                _skinsUIContextDataService.GetRarityVisual(config.Rarity),
                _skinsUIContextDataService.GetLoudness(config.Rarity),
                true,
                _skinSellService.GetSellPrice(skin),
                skin.IsStatTrak,
                skin.IsSouvenir);
        }

        public SkinCardData Create(SkinConfig config)
        {
            return new SkinCardData(
                config,
                CreateIconSource(config),
                config.WeaponName,
                config.Name,
                string.Empty,
                string.Empty,
                false,
                0f,
                config.Rarity,
                _skinsUIContextDataService.GetRarityVisual(config.Rarity),
                _skinsUIContextDataService.GetLoudness(config.Rarity),
                false,
                default,
                false,
                false);
        }

        public SkinCardData Create(SkinConfig config, Money price)
        {
            return WithPrice(Create(config), price);
        }

        public SkinCardData Create(Skin skin, Money price)
        {
            return WithPrice(Create(skin), price);
        }

        private SkinCardData WithPrice(SkinCardData data, Money price)
        {
            return new SkinCardData(
                data.Config,
                data.Icon,
                data.WeaponName,
                data.Name,
                data.WearShortName,
                data.WearName,
                data.HasFloat,
                data.FloatValue,
                data.Rarity,
                data.RarityVisual,
                data.Loudness,
                true,
                price,
                data.IsStatTrak,
                data.IsSouvenir);
        }
    }
}
