using Features.Inventory.Data;
using Features.Inventory.UI.Panels;
using Features.Skins.Configs;
using Features.Skins.Data;
using Shared.ContentLoading;

namespace Features.Inventory.Services
{
    public interface ISkinCardDataFactory
    {
        public SkinPresentation CreatePresentation(Skin skin);
        public SkinPresentation CreatePresentation(SkinConfig config);
        public ContentImageSource CreateIconSource(SkinConfig config);
        public SkinView.Data CreateCardData(Skin skin);
        public SkinPickerEntry CreateEntry(Skin skin);
    }
}
