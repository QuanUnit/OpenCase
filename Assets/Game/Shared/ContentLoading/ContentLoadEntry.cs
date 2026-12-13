using System;
using Cysharp.Threading.Tasks;
using Object = UnityEngine.Object;

namespace Shared.ContentLoading
{
    internal sealed class ContentLoadEntry
    {
        public ContentLoadEntry(ContentKey key, Type assetType)
        {
            Key = key;
            AssetType = assetType;
            State = ContentLoadState.Loading;
            Completion = new UniTaskCompletionSource();
        }

        public ContentKey Key { get; }

        public Type AssetType { get; }

        public IContentLoadOperation Operation { get; set; }

        public ContentLoadState State { get; set; }

        public Object Asset { get; set; }

        public int HandlesCount { get; set; }

        public bool IsActive { get; set; }

        public ContentGroup Group { get; set; }

        public UniTaskCompletionSource Completion { get; }
    }
}
