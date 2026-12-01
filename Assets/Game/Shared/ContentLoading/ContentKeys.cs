using UnityEngine.AddressableAssets;

namespace Shared.ContentLoading
{
    public static class ContentKeys
    {
        public static ContentKey From(AssetReference reference)
        {
            return new ContentKey(reference.AssetGUID, reference.SubObjectName);
        }
    }
}
