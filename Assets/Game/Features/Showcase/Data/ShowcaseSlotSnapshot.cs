using Features.Skins.Data;

namespace Features.Showcase.Data
{
    public readonly struct ShowcaseSlotSnapshot
    {
        public SkinInstanceId SkinId { get; }

        public ShowcaseSlotSnapshot(SkinInstanceId skinId)
        {
            SkinId = skinId;
        }
    }
}
