using UnityEngine;

namespace Shared.Tools.UI
{
    public static class ReelWindowMath
    {
        private const float BoundaryTolerance = 0.001f;

        public static int GetFirstIndex(float scroll, float step, int itemsCount, int windowCount)
        {
            var index = Mathf.FloorToInt(scroll / step + BoundaryTolerance);
            var maxIndex = Mathf.Max(0, itemsCount - windowCount);

            return Mathf.Clamp(index, 0, maxIndex);
        }
    }
}
