using UnityEngine;

namespace Features.Levels.Data
{
    public readonly struct LevelBadgeShape
    {
        public int PointsStart { get; }

        public int PointsCount { get; }

        public Color Color { get; }

        public bool IsOutlined { get; }

        public bool IsGlossy { get; }

        public LevelBadgeShape(int pointsStart, int pointsCount, Color color, bool isOutlined, bool isGlossy)
        {
            PointsStart = pointsStart;
            PointsCount = pointsCount;
            Color = color;
            IsOutlined = isOutlined;
            IsGlossy = isGlossy;
        }
    }
}
