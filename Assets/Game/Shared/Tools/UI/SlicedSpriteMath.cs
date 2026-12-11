using UnityEngine;

namespace Shared.Tools.UI
{
    public static class SlicedSpriteMath
    {
        private const float DistortionTolerance = 0.001f;
        private const float MinimumPixelsPerUnitMultiplier = 0.01f;
        private const float RoundingStepsPerUnit = 100f;

        public static float GetMinimumMultiplier(Vector4 border, Vector2 size)
        {
            if (size.x <= 0f || size.y <= 0f)
            {
                return 1f;
            }

            var horizontalBorder = border.x + border.z;
            var verticalBorder = border.y + border.w;

            var horizontalMultiplier = horizontalBorder / size.x;
            var verticalMultiplier = verticalBorder / size.y;

            return Mathf.Max(1f, horizontalMultiplier, verticalMultiplier);
        }

        public static bool IsDistorted(Vector4 border, Vector2 size, float multiplier)
        {
            if (size.x <= 0f || size.y <= 0f)
            {
                return false;
            }

            var safeMultiplier = Mathf.Max(multiplier, MinimumPixelsPerUnitMultiplier);
            var horizontalBorder = (border.x + border.z) / safeMultiplier;
            var verticalBorder = (border.y + border.w) / safeMultiplier;

            return horizontalBorder > size.x + DistortionTolerance || verticalBorder > size.y + DistortionTolerance;
        }

        public static Vector4 ScaleBorder(Vector4 border, float spritePixelsPerUnit, float referencePixelsPerUnit)
        {
            return border * (referencePixelsPerUnit / spritePixelsPerUnit);
        }

        public static float RoundUpMultiplier(float multiplier)
        {
            var steps = Mathf.Ceil(multiplier * RoundingStepsPerUnit - DistortionTolerance);

            return steps / RoundingStepsPerUnit;
        }
    }
}
