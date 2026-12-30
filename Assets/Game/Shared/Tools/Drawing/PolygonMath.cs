using System.Collections.Generic;
using UnityEngine;

namespace Shared.Tools.Drawing
{
    public static class PolygonMath
    {
        public static float GetSignedArea(IReadOnlyList<Vector2> points, int start, int count)
        {
            var doubledArea = 0f;

            for (var index = 0; index < count; index++)
            {
                doubledArea += Cross(points[start + index], points[start + (index + 1) % count]);
            }

            return doubledArea * 0.5f;
        }

        public static Vector2 GetOffsetPoint(IReadOnlyList<Vector2> points, int start, int count, int index, float distance, float miterLimit)
        {
            var orientation = Mathf.Sign(GetSignedArea(points, start, count));
            var previous = points[start + (index + count - 1) % count];
            var current = points[start + index];
            var next = points[start + (index + 1) % count];

            var firstNormal = GetOutwardNormal(previous, current, orientation);
            var secondNormal = GetOutwardNormal(current, next, orientation);
            var bisector = (firstNormal + secondNormal).normalized;

            if (bisector == Vector2.zero)
            {
                return current + firstNormal * distance;
            }

            var miter = Mathf.Min(1f / Mathf.Max(Vector2.Dot(bisector, firstNormal), Mathf.Epsilon), miterLimit);

            return current + bisector * (distance * miter);
        }

        public static float Cross(Vector2 first, Vector2 second)
        {
            return first.x * second.y - first.y * second.x;
        }

        private static Vector2 GetOutwardNormal(Vector2 from, Vector2 to, float orientation)
        {
            var direction = (to - from).normalized;

            return new Vector2(direction.y, -direction.x) * orientation;
        }
    }
}
