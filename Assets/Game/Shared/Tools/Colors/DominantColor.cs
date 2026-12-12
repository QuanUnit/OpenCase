using System.Collections.Generic;
using UnityEngine;

namespace Shared.Tools.Colors
{
    public static class DominantColor
    {
        private const float FullCircleDegrees = 360f;

        public static bool TryGetDominant(IReadOnlyList<Color32> pixels, DominantColorSettings settings, out Color32 color)
        {
            color = default;

            var bucketsCount = Mathf.RoundToInt(FullCircleDegrees / settings.HueBucketDegrees);
            var weights = new float[bucketsCount];
            var sums = new Vector3[bucketsCount];
            var opaqueCount = 0;

            for (var index = 0; index < pixels.Count; index++)
            {
                var pixel = pixels[index];

                if (pixel.a < settings.MinAlpha)
                {
                    continue;
                }

                Color.RGBToHSV(pixel, out var hue, out var saturation, out var value);

                if (value < settings.MinValue)
                {
                    continue;
                }

                opaqueCount++;

                if (saturation < settings.GreySaturation)
                {
                    continue;
                }

                var bucket = Mathf.RoundToInt(hue * FullCircleDegrees / settings.HueBucketDegrees) % bucketsCount;
                var weight = saturation * saturation * value;

                weights[bucket] += weight;
                sums[bucket] += new Vector3(pixel.r, pixel.g, pixel.b) * weight;
            }

            var bestBucket = -1;

            for (var bucket = 0; bucket < bucketsCount; bucket++)
            {
                if (weights[bucket] > 0f && (bestBucket < 0 || weights[bucket] > weights[bestBucket]))
                {
                    bestBucket = bucket;
                }
            }

            if (bestBucket < 0 || weights[bestBucket] / opaqueCount < settings.MinWeightShare)
            {
                return false;
            }

            var average = sums[bestBucket] / weights[bestBucket];
            var maxChannel = Mathf.Max(average.x, Mathf.Max(average.y, average.z));
            var scale = settings.TargetMaxChannel / maxChannel;

            color = new Color32(ToByte(average.x * scale), ToByte(average.y * scale), ToByte(average.z * scale), byte.MaxValue);
            return true;
        }

        private static byte ToByte(float channel)
        {
            return (byte)Mathf.Clamp(Mathf.RoundToInt(channel), byte.MinValue, byte.MaxValue);
        }
    }
}
