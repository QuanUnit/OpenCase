using System;
using System.Collections.Generic;
using UnityEngine;

namespace Shared.Tools.Drawing
{
    public static class PolygonTriangulator
    {
        public static void Triangulate(IReadOnlyList<Vector2> points, int start, int count, List<int> indices)
        {
            indices.Clear();

            Span<int> remaining = stackalloc int[count];
            var orientation = Mathf.Sign(PolygonMath.GetSignedArea(points, start, count));

            for (var index = 0; index < count; index++)
            {
                remaining[index] = start + index;
            }

            var remainingCount = count;

            while (remainingCount > 3)
            {
                var earIndex = FindEar(points, remaining.Slice(0, remainingCount), orientation);

                AddTriangle(remaining, remainingCount, earIndex, indices);

                for (var index = earIndex; index < remainingCount - 1; index++)
                {
                    remaining[index] = remaining[index + 1];
                }

                remainingCount--;
            }

            AddTriangle(remaining, remainingCount, 1, indices);
        }

        private static int FindEar(IReadOnlyList<Vector2> points, ReadOnlySpan<int> remaining, float orientation)
        {
            for (var index = 0; index < remaining.Length; index++)
            {
                if (IsEar(points, remaining, index, orientation) == true)
                {
                    return index;
                }
            }

            return 0;
        }

        private static bool IsEar(IReadOnlyList<Vector2> points, ReadOnlySpan<int> remaining, int index, float orientation)
        {
            var previousIndex = (index + remaining.Length - 1) % remaining.Length;
            var nextIndex = (index + 1) % remaining.Length;
            var previous = points[remaining[previousIndex]];
            var current = points[remaining[index]];
            var next = points[remaining[nextIndex]];

            if (PolygonMath.Cross(current - previous, next - current) * orientation <= 0f)
            {
                return false;
            }

            for (var otherIndex = 0; otherIndex < remaining.Length; otherIndex++)
            {
                if (otherIndex == previousIndex || otherIndex == index || otherIndex == nextIndex)
                {
                    continue;
                }

                if (IsInside(points[remaining[otherIndex]], previous, current, next, orientation) == true)
                {
                    return false;
                }
            }

            return true;
        }

        private static bool IsInside(Vector2 point, Vector2 first, Vector2 second, Vector2 third, float orientation)
        {
            return PolygonMath.Cross(second - first, point - first) * orientation > 0f
                && PolygonMath.Cross(third - second, point - second) * orientation > 0f
                && PolygonMath.Cross(first - third, point - third) * orientation > 0f;
        }

        private static void AddTriangle(ReadOnlySpan<int> remaining, int remainingCount, int index, List<int> indices)
        {
            indices.Add(remaining[(index + remainingCount - 1) % remainingCount]);
            indices.Add(remaining[index]);
            indices.Add(remaining[(index + 1) % remainingCount]);
        }
    }
}
