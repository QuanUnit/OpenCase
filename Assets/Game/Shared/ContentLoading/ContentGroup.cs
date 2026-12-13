using System.Collections.Generic;

namespace Shared.ContentLoading
{
    internal sealed class ContentGroup
    {
        public ContentGroup(string assetGuid)
        {
            AssetGuid = assetGuid;
        }

        public string AssetGuid { get; }

        public List<ContentLoadEntry> Entries { get; } = new List<ContentLoadEntry>();

        public int ActiveEntriesCount { get; set; }

        public long SizeBytes { get; set; }

        public LinkedListNode<ContentGroup> CacheNode { get; set; }
    }
}
