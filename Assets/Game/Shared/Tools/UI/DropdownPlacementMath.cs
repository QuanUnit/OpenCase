using UnityEngine;

namespace Shared.Tools.UI
{
    public static class DropdownPlacementMath
    {
        public static Vector2 GetOffset(Rect list, Rect anchor, Rect area)
        {
            return new Vector2(GetHorizontalOffset(list, area), GetVerticalOffset(list, anchor, area));
        }

        private static float GetHorizontalOffset(Rect list, Rect area)
        {
            var shifted = Mathf.Min(0f, area.xMax - list.xMax);

            return Mathf.Max(shifted, area.xMin - list.xMin);
        }

        private static float GetVerticalOffset(Rect list, Rect anchor, Rect area)
        {
            if (list.yMin >= area.yMin)
            {
                return Mathf.Min(0f, area.yMax - list.yMax);
            }

            var flippedBottom = anchor.yMax + (anchor.yMin - list.yMax);

            if (flippedBottom >= area.yMin && flippedBottom + list.height <= area.yMax)
            {
                return flippedBottom - list.yMin;
            }

            return Mathf.Min(area.yMin - list.yMin, area.yMax - list.yMax);
        }
    }
}
