using Features.Skins.Data;

namespace Features.OthersDrop.Services
{
    public interface IOthersDropGenerator
    {
        public bool TryNext(out Skin skin);
    }
}
