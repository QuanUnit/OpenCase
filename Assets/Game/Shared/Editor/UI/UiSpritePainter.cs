using UnityEngine;

namespace Shared.Editor.UI
{
    public static class UiSpritePainter
    {
        public static float RingAlpha(Vector2 point, Vector2 size, float cornerRadius, float thickness)
        {
            var halfSize = size * 0.5f;
            var distance = RoundedRectDistance(point - halfSize, halfSize, cornerRadius);

            return Coverage(RingDistance(distance, thickness));
        }

        public static float DashedRingAlpha(Vector2 point, Vector2 size, float cornerRadius, float thickness, float dashLength, float gapLength)
        {
            var ring = RingAlpha(point, size, cornerRadius, thickness);

            if (ring <= 0f)
            {
                return 0f;
            }

            var halfSize = size * 0.5f;
            var centered = point - halfSize;
            var straightHalf = halfSize - Vector2.one * cornerRadius;
            var horizontalDistance = Mathf.Abs(centered.x);
            var verticalDistance = Mathf.Abs(centered.y);
            var period = dashLength + gapLength;

            if (horizontalDistance > straightHalf.x && verticalDistance > straightHalf.y)
            {
                var local = new Vector2(horizontalDistance - straightHalf.x, verticalDistance - straightHalf.y);
                var centerlineRadius = cornerRadius - thickness * 0.5f;
                var arcPosition = Mathf.Atan2(local.y, local.x) * centerlineRadius;
                var arcLength = Mathf.PI * 0.5f * centerlineRadius;

                return ring * DashCoverage(arcPosition, arcLength, period, dashLength);
            }

            if (horizontalDistance <= straightHalf.x)
            {
                return ring * DashCoverage(centered.x + straightHalf.x, straightHalf.x * 2f, period, dashLength);
            }

            return ring * DashCoverage(centered.y + straightHalf.y, straightHalf.y * 2f, period, dashLength);
        }

        public static float LinearGradientProgress(Vector2 uv, float angleDegrees)
        {
            var radians = angleDegrees * Mathf.Deg2Rad;
            var direction = new Vector2(Mathf.Sin(radians), Mathf.Cos(radians));
            var length = Mathf.Abs(direction.x) + Mathf.Abs(direction.y);
            var centered = uv - Vector2.one * 0.5f;

            return Mathf.Clamp01(Vector2.Dot(centered, direction) / length + 0.5f);
        }

        public static float ThreeStopRamp(float progress, float startValue, float middlePosition, float middleValue, float endValue)
        {
            if (progress <= middlePosition)
            {
                return Mathf.Lerp(startValue, middleValue, progress / middlePosition);
            }

            return Mathf.Lerp(middleValue, endValue, (progress - middlePosition) / (1f - middlePosition));
        }

        public static float SheenAlpha(float progress, float fadeEnd)
        {
            return 1f - SmootherStep(0f, fadeEnd, progress);
        }

        public static float EllipseLightAlpha(Vector2 uv, Vector2 center, Vector2 radii)
        {
            var offset = uv - center;
            var distance = new Vector2(offset.x / radii.x, offset.y / radii.y).magnitude;

            return SmoothFalloff(distance);
        }

        public static float LightBeamAlpha(Vector2 uv, float topHalfWidth, float bottomHalfWidth, float topEdgeSoftness, float bottomEdgeSoftness, float topFadeLength, float edgeDimming)
        {
            var depth = 1f - uv.y;
            var halfWidth = Mathf.Lerp(topHalfWidth, bottomHalfWidth, depth);
            var softness = Mathf.Lerp(topEdgeSoftness, bottomEdgeSoftness, depth);
            var offset = Mathf.Abs(uv.x - 0.5f);

            var shape = 1f - SmootherStep(halfWidth - softness, halfWidth + softness, offset);
            var profile = 1f - edgeDimming * SmootherStep(0f, halfWidth + softness, offset);
            var across = shape * profile;
            var along = SmoothFalloff(depth);
            var entry = SmootherStep(0f, topFadeLength, depth);

            return across * along * entry;
        }

        public static float GlassGlareAlpha(Vector2 uv, float slope, float firstStart, float firstEnd, float secondStart, float secondEnd, float secondStrength, float softness)
        {
            var progress = uv.x + (1f - uv.y) * slope;
            var first = BandAlpha(progress, firstStart, firstEnd, softness);
            var second = BandAlpha(progress, secondStart, secondEnd, softness) * secondStrength;

            return Mathf.Max(first, second);
        }

        private static float BandAlpha(float progress, float start, float end, float softness)
        {
            return SmootherStep(start - softness, start + softness, progress) * (1f - SmootherStep(end - softness, end + softness, progress));
        }

        public static float RaysAlpha(Vector2 offset, float outerRadius, int rayCount, float rayFraction, float innerFadeStart, float outerFadeEnd, float edgeSoftnessDegrees)
        {
            var radius = offset.magnitude;
            var period = 2f * Mathf.PI / rayCount;
            var angle = Mathf.Atan2(offset.y, offset.x);
            var phase = Mathf.Repeat(angle, period) - period * 0.5f;
            var halfRay = period * rayFraction * 0.5f;

            var feather = Mathf.Max(1f, edgeSoftnessDegrees * Mathf.Deg2Rad * radius);
            var angular = Coverage((Mathf.Abs(phase) - halfRay) * radius / feather);
            var radial = 1f - SmootherStep(innerFadeStart, outerFadeEnd, radius / outerRadius);

            return angular * radial;
        }

        public static float CardGlowAlpha(Vector2 point, Vector2 size, float inset, float cornerRadius, float rimThickness, float glowWidth, float glowStrength)
        {
            var halfSize = size * 0.5f;
            var innerHalfSize = halfSize - Vector2.one * inset;
            var distance = RoundedRectDistance(point - halfSize, innerHalfSize, cornerRadius);

            if (distance < 0f)
            {
                return 0f;
            }

            var rim = Coverage(distance - rimThickness);
            var glow = glowStrength * GlowFalloff(distance / glowWidth);

            return Screen(rim, glow);
        }

        public static float SoftDotAlpha(float normalizedRadius, float coreRadius)
        {
            return 1f - SmootherStep(coreRadius, 1f, normalizedRadius);
        }

        public static float ShockwaveAlpha(float distance, float ringRadius, float coreHalfWidth, float innerGlowWidth, float outerGlowWidth, float glowStrength)
        {
            var offset = distance - ringRadius;
            var absoluteOffset = Mathf.Abs(offset);

            var core = 1f - SmootherStep(coreHalfWidth - 1f, coreHalfWidth + 1f, absoluteOffset);
            var glowWidth = offset < 0f ? innerGlowWidth : outerGlowWidth;
            var glow = glowStrength * GlowFalloff(absoluteOffset / glowWidth);

            return Screen(core, glow);
        }

        public static float ScanlinesAlpha(int row, int period, int lineThickness)
        {
            return row % period < lineThickness ? 1f : 0f;
        }

        public static float ScanBarAlpha(float normalizedOffset, float coreWidth, float haloStrength)
        {
            var distance = Mathf.Abs(normalizedOffset);

            var core = Gaussian(distance / coreWidth);
            var halo = haloStrength * GlowFalloff(distance);

            return Screen(core, halo);
        }

        public static float SparkleAlpha(Vector2 normalizedPoint, float rayWidth, float rayTipScale, float coreRadius, float haloRadius, float haloStrength)
        {
            var horizontalDistance = Mathf.Abs(normalizedPoint.x);
            var verticalDistance = Mathf.Abs(normalizedPoint.y);
            var radius = normalizedPoint.magnitude;

            var horizontalRay = SparkleRayAlpha(horizontalDistance, verticalDistance, rayWidth, rayTipScale);
            var verticalRay = SparkleRayAlpha(verticalDistance, horizontalDistance, rayWidth, rayTipScale);
            var core = Gaussian(radius / coreRadius);
            var halo = haloStrength * GlowFalloff(radius / haloRadius);

            return Mathf.Clamp01(Screen(Screen(horizontalRay, verticalRay), Screen(core, halo)));
        }

        private static float SparkleRayAlpha(float along, float across, float rayWidth, float rayTipScale)
        {
            var width = rayWidth * Mathf.Lerp(1f, rayTipScale, along);

            return SmoothFalloff(along) * Gaussian(across / width);
        }

        private static float DashCoverage(float position, float length, float period, float dashLength)
        {
            var count = Mathf.Max(1, Mathf.RoundToInt(length / period));
            var fittedPeriod = length / count;
            var fittedDash = dashLength * fittedPeriod / period;
            var phase = Mathf.Repeat(position, fittedPeriod);
            var distance = Mathf.Abs(phase - fittedPeriod * 0.5f) - fittedDash * 0.5f;

            return Coverage(distance);
        }

        private static float RoundedRectDistance(Vector2 centered, Vector2 halfSize, float radius)
        {
            var cornerX = Mathf.Abs(centered.x) - halfSize.x + radius;
            var cornerY = Mathf.Abs(centered.y) - halfSize.y + radius;
            var outside = new Vector2(Mathf.Max(cornerX, 0f), Mathf.Max(cornerY, 0f)).magnitude;
            var inside = Mathf.Min(Mathf.Max(cornerX, cornerY), 0f);

            return outside + inside - radius;
        }

        private static float RingDistance(float distance, float thickness)
        {
            var halfThickness = thickness * 0.5f;

            return Mathf.Abs(distance + halfThickness) - halfThickness;
        }

        private static float Coverage(float signedDistance)
        {
            return Mathf.Clamp01(0.5f - signedDistance);
        }

        private static float SmootherStep(float edge0, float edge1, float value)
        {
            var progress = Mathf.Clamp01((value - edge0) / (edge1 - edge0));

            return progress * progress * progress * (progress * (progress * 6f - 15f) + 10f);
        }

        private static float SmoothFalloff(float distance)
        {
            return 1f - SmootherStep(0f, 1f, distance);
        }

        private static float GlowFalloff(float distance)
        {
            var falloff = SmoothFalloff(distance);

            return falloff * falloff;
        }

        private static float Gaussian(float distance)
        {
            return Mathf.Exp(-distance * distance);
        }

        private static float Screen(float first, float second)
        {
            return 1f - (1f - first) * (1f - second);
        }
    }
}
