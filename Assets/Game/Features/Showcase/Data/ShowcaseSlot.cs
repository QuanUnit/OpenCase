using Features.Skins.Data;

namespace Features.Showcase.Data
{
    public readonly struct ShowcaseSlot
    {
        public SkinInstanceId SkinId { get; }
        public bool IsEmpty => SkinId == null;

        public ShowcaseSlot(SkinInstanceId skinId)
        {
            SkinId = skinId;
        }
    }
}
