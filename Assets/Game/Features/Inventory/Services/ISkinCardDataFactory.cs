using Features.Inventory.Data;
using Features.Inventory.UI.Panels;
using Features.Skins.Data;

namespace Features.Inventory.Services
{
    public interface ISkinCardDataFactory
    {
        public SkinView.Data CreateCardData(Skin skin);
        public SkinPickerEntry CreateEntry(Skin skin);
    }
}
