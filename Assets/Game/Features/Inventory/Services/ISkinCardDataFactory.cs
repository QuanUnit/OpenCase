using Features.Inventory.Data;
using Features.Skins.Configs;
using Features.Skins.Data;
using Shared.ContentLoading;
using Shared.Economy;

namespace Features.Inventory.Services
{
    public interface ISkinCardDataFactory
    {
        public ContentImageSource CreateIconSource(SkinConfig config);
        public SkinPickerEntry CreateEntry(Skin skin);
        public SkinCardData Create(Skin skin);
        public SkinCardData Create(SkinConfig config);
        public SkinCardData Create(SkinConfig config, Money price);
        public SkinCardData Create(Skin skin, Money price);
    }
}
