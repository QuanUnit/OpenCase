using System;
using System.Collections.Generic;
using UnityEngine;

namespace Features.Levels.Data
{
    [Serializable]
    public class LevelBadgeTier
    {
        public float Scale => _scale;
        public float CenterY => _centerY;
        public bool SmallUsesNextPalette => _smallUsesNextPalette;
        public IReadOnlyList<LevelBadgePart> Parts => _parts;
        public IReadOnlyList<LevelBadgeSmallGroup> Small => _small;

        [SerializeField] private string _name;
        [SerializeField] private float _scale = 1f;
        [SerializeField] private float _centerY;
        [SerializeField] private bool _smallUsesNextPalette;
        [SerializeField] private List<LevelBadgePart> _parts = new List<LevelBadgePart>();
        [SerializeField] private List<LevelBadgeSmallGroup> _small = new List<LevelBadgeSmallGroup>();
    }
}
