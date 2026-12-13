using System.Collections.Generic;
using Shared.ContentLoading;
using Object = UnityEngine.Object;

namespace Shared.Tests.EditMode
{
    public class FakeContentSizeEstimator : IContentSizeEstimator
    {
        private readonly Dictionary<Object, ContentMemory> _memories = new Dictionary<Object, ContentMemory>();

        public void Set(Object asset, Object owner, long bytes)
        {
            _memories[asset] = new ContentMemory(owner, bytes);
        }

        public bool TryEstimate(Object asset, out ContentMemory memory)
        {
            return _memories.TryGetValue(asset, out memory);
        }
    }
}
