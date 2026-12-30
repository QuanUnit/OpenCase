using Features.Levels.Configs;
using Features.Levels.Data;
using UnityEngine;

namespace Features.Levels.Services
{
    public static class LevelBadgeComposer
    {
        private const float OpaqueAlpha = 1f;

        public static void Compose(LevelBadgeConfig config, int level, LevelBadgeDrawing result)
        {
            result.Clear();

            var tier = config.Tiers[config.GetTierIndex(level)];
            var frame = new Frame(tier.Scale, tier.CenterY, Vector2.zero, 1f, OpaqueAlpha);

            AddParts(config, level, tier, frame, result);
            AddSmallParts(config, level, tier, frame, result);
        }

        public static void ComposeMerge(LevelBadgeConfig config, int roundLevel, float normalized, LevelBadgeDrawing result)
        {
            result.Clear();

            var previousLevel = roundLevel - 1;
            var previousTier = config.Tiers[config.GetTierIndex(previousLevel)];
            var tier = config.Tiers[config.GetTierIndex(roundLevel)];
            var mergeCenter = GetMergeCenter(tier);

            var blend = Mathf.SmoothStep(0f, 1f, normalized);
            var scale = Mathf.Lerp(previousTier.Scale, tier.Scale, blend);
            var centerY = Mathf.Lerp(previousTier.CenterY, tier.CenterY, blend);

            var gather = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0f, config.MergeGatherEnd, normalized));
            var emerge = Mathf.InverseLerp(config.MergeEmergeStart, 1f, normalized);
            var emergeAlpha = Mathf.InverseLerp(0f, 0.5f, emerge);
            var fadeAlpha = 1f - Mathf.InverseLerp(0.5f, 1f, emerge);
            var gatherScale = Mathf.Lerp(1f, config.MergeMinScale, gather);
            var emergeScale = Mathf.Lerp(config.MergeMinScale, 1f, Mathf.SmoothStep(0f, 1f, emerge));

            AddParts(config, previousLevel, previousTier, new Frame(scale, centerY, Vector2.zero, 1f, fadeAlpha), result);
            AddParts(config, roundLevel, tier, false, new Frame(scale, centerY, Vector2.zero, 1f, emergeAlpha), result);
            AddGatheringParts(config, previousLevel, previousTier, mergeCenter, gather, new Frame(scale, centerY, mergeCenter, gatherScale, 1f - emergeAlpha), result);
            AddParts(config, roundLevel, tier, true, new Frame(scale, centerY, mergeCenter, emergeScale, emergeAlpha), result);
        }

        public static float GetGloss(LevelBadgeConfig config, int level)
        {
            return Mathf.InverseLerp(config.GlossFromLevel, config.GlossToLevel, level) * config.GlossAlpha;
        }

        private static void AddParts(LevelBadgeConfig config, int level, LevelBadgeTier tier, Frame frame, LevelBadgeDrawing result)
        {
            foreach (var part in tier.Parts)
            {
                AddShape(part, GetPartColor(config, level, part), frame, result);
            }
        }

        private static void AddParts(LevelBadgeConfig config, int level, LevelBadgeTier tier, bool isMergeResult, Frame frame, LevelBadgeDrawing result)
        {
            foreach (var part in tier.Parts)
            {
                if (part.IsMergeResult == isMergeResult)
                {
                    AddShape(part, GetPartColor(config, level, part), frame, result);
                }
            }
        }

        private static void AddSmallParts(LevelBadgeConfig config, int level, LevelBadgeTier tier, Frame frame, LevelBadgeDrawing result)
        {
            var count = config.GetSmallPartsCount(level);

            if (count == 0)
            {
                return;
            }

            var palette = GetSmallPalette(config, level, tier);

            foreach (var part in tier.Small[count - 1].Parts)
            {
                AddShape(part, palette.GetColor(part.Role, part.Shade), frame, result);
            }
        }

        private static void AddGatheringParts(LevelBadgeConfig config, int level, LevelBadgeTier tier, Vector2 mergeCenter, float gather, Frame frame, LevelBadgeDrawing result)
        {
            var palette = GetSmallPalette(config, level, tier);

            foreach (var part in tier.Small[config.GetSmallPartsCount(level) - 1].Parts)
            {
                var offset = (mergeCenter - GetCenter(part)) * gather;
                var gatheringFrame = new Frame(frame.Scale, frame.CenterY, GetCenter(part), frame.PartScale, frame.Alpha, offset);

                AddShape(part, palette.GetColor(part.Role, part.Shade), gatheringFrame, result);
            }
        }

        private static void AddShape(LevelBadgePart part, Color color, Frame frame, LevelBadgeDrawing result)
        {
            if (frame.Alpha <= 0f)
            {
                return;
            }

            var pointsStart = result.Points.Count;

            foreach (var point in part.Points)
            {
                result.Points.Add(frame.Apply(point));
            }

            color.a *= frame.Alpha;

            result.Shapes.Add(new LevelBadgeShape(pointsStart, part.Points.Count, color, part.IsOutlined, part.IsGlossy));
        }

        private static Color GetPartColor(LevelBadgeConfig config, int level, LevelBadgePart part)
        {
            var tierIndex = config.GetTierIndex(level);
            var color = config.Palettes[tierIndex].GetColor(part.Role, part.Shade);

            if (part.ColorStep < 0)
            {
                return color;
            }

            var share = Mathf.Clamp01((float)(config.GetPassedColorLevels(level) - part.ColorStep) / part.ColorSpan);

            return Color.Lerp(color, GetNextPalette(config, tierIndex).GetColor(part.Role, part.Shade), share);
        }

        private static LevelBadgePalette GetSmallPalette(LevelBadgeConfig config, int level, LevelBadgeTier tier)
        {
            var tierIndex = config.GetTierIndex(level);

            return tier.SmallUsesNextPalette == true ? GetNextPalette(config, tierIndex) : config.Palettes[tierIndex];
        }

        private static LevelBadgePalette GetNextPalette(LevelBadgeConfig config, int tierIndex)
        {
            return config.Palettes[Mathf.Min(tierIndex + 1, config.Palettes.Count - 1)];
        }

        private static Vector2 GetMergeCenter(LevelBadgeTier tier)
        {
            var sum = Vector2.zero;
            var count = 0;

            foreach (var part in tier.Parts)
            {
                if (part.IsMergeResult == true)
                {
                    sum += GetCenter(part);
                    count++;
                }
            }

            return sum / count;
        }

        private static Vector2 GetCenter(LevelBadgePart part)
        {
            var sum = Vector2.zero;

            foreach (var point in part.Points)
            {
                sum += point;
            }

            return sum / part.Points.Count;
        }

        private readonly struct Frame
        {
            public float Scale { get; }

            public float CenterY { get; }

            public float PartScale { get; }

            public float Alpha { get; }

            private readonly Vector2 _pivot;
            private readonly Vector2 _offset;

            public Frame(float scale, float centerY, Vector2 pivot, float partScale, float alpha, Vector2 offset = default)
            {
                Scale = scale;
                CenterY = centerY;
                PartScale = partScale;
                Alpha = alpha;
                _pivot = pivot;
                _offset = offset;
            }

            public Vector2 Apply(Vector2 point)
            {
                var scaledPoint = _pivot + (point - _pivot) * PartScale + _offset;

                return new Vector2(scaledPoint.x, scaledPoint.y - CenterY) * Scale;
            }
        }
    }
}
