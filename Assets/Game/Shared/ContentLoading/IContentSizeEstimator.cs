using Object = UnityEngine.Object;

namespace Shared.ContentLoading
{
    public interface IContentSizeEstimator
    {
        bool TryEstimate(Object asset, out ContentMemory memory);
    }
}
