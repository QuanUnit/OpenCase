using System;

namespace Shared.ContentLoading
{
    public readonly struct ContentKey : IEquatable<ContentKey>
    {
        public ContentKey(string assetGuid, string subObjectName)
        {
            AssetGuid = assetGuid;
            SubObjectName = subObjectName ?? string.Empty;
        }

        public string AssetGuid { get; }

        public string SubObjectName { get; }

        public bool Equals(ContentKey other)
        {
            return string.Equals(AssetGuid, other.AssetGuid, StringComparison.Ordinal)
                   && string.Equals(SubObjectName, other.SubObjectName, StringComparison.Ordinal);
        }

        public override bool Equals(object obj)
        {
            return obj is ContentKey other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(AssetGuid, SubObjectName);
        }

        public override string ToString()
        {
            return SubObjectName.Length == 0 ? AssetGuid : $"{AssetGuid}[{SubObjectName}]";
        }
    }
}
