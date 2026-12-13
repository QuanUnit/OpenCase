using UnityEngine;

namespace Shared.Tools.UI
{
    public static class ScrollTargetMath
    {
        public static float GetTopToShow(float blockTop, float blockHeight, float viewportHeight, float bottomInset, float margin)
        {
            if (blockTop + blockHeight + bottomInset <= viewportHeight)
            {
                return 0f;
            }

            return Mathf.Max(0f, blockTop - margin);
        }
    }
}
