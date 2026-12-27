using UnityEngine;

namespace Shared.Tools.UI
{
    public static class ReelHeightMath
    {
        public static float GetSlotHeight(int count, float availableHeight, float preferredHeight, float minHeight, float spacing, float cellToSlotRatio)
        {
            var sharedHeight = (availableHeight - (count - 1) * spacing) / count / cellToSlotRatio;

            return Mathf.Max(minHeight, Mathf.Min(preferredHeight, sharedHeight));
        }
    }
}
