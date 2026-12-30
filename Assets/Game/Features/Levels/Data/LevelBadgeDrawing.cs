using System.Collections.Generic;
using UnityEngine;

namespace Features.Levels.Data
{
    public class LevelBadgeDrawing
    {
        public List<Vector2> Points { get; } = new List<Vector2>();

        public List<LevelBadgeShape> Shapes { get; } = new List<LevelBadgeShape>();

        public void Clear()
        {
            Points.Clear();
            Shapes.Clear();
        }
    }
}
