using UnityEngine;

namespace Shared.Tools.Mathematics
{
    public static class GridCapacity
    {
        public static int CountFitting(float available, float cell, float spacing, float paddingStart, float paddingEnd)
        {
            var usable = available - paddingStart - paddingEnd + spacing;
            var count = Mathf.FloorToInt(usable / (cell + spacing));

            return Mathf.Max(1, count);
        }

        public static float GetCellSize(float available, int count, float spacing, float paddingStart, float paddingEnd)
        {
            var usable = available - paddingStart - paddingEnd - spacing * (count - 1);

            return Mathf.Floor(usable / count);
        }
    }
}
