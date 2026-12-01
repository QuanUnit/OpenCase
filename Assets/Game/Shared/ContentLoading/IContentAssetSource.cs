using UnityEngine.AddressableAssets;
using Object = UnityEngine.Object;

namespace Shared.ContentLoading
{
    public interface IContentAssetSource
    {
        IContentLoadOperation Begin<T>(AssetReference reference) where T : Object;

        void Release(IContentLoadOperation operation);
    }
}
