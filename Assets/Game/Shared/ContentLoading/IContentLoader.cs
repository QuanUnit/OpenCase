using UnityEngine.AddressableAssets;
using Object = UnityEngine.Object;

namespace Shared.ContentLoading
{
    public interface IContentLoader
    {
        int TrackedKeysCount { get; }

        ContentHandle<T> Acquire<T>(AssetReference reference) where T : Object;
    }
}
