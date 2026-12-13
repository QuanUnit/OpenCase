using Object = UnityEngine.Object;

namespace Shared.ContentLoading
{
    public readonly struct ContentMemory
    {
        public ContentMemory(Object owner, long bytes)
        {
            Owner = owner;
            Bytes = bytes;
        }

        public Object Owner { get; }

        public long Bytes { get; }
    }
}
