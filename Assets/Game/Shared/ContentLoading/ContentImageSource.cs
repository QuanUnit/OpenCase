using UnityEngine.AddressableAssets;

namespace Shared.ContentLoading
{
    public readonly struct ContentImageSource
    {
        public ContentImageSource(IContentLoader loader, AssetReference reference)
        {
            Loader = loader;
            Reference = reference;
        }

        public IContentLoader Loader { get; }

        public AssetReference Reference { get; }

        public bool IsEmpty => Loader == null || Reference == null || string.IsNullOrEmpty(Reference.AssetGUID) == true;
    }
}
