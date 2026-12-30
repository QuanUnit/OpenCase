using System.Collections.Generic;
using System.Linq;
using Features.Levels.Data;
using UnityEngine;

namespace Features.Levels.Configs
{
    [CreateAssetMenu(menuName = "Configs/Levels/" + nameof(LevelBadgeConfig), fileName = nameof(LevelBadgeConfig))]
    public class LevelBadgeConfig : ScriptableObject
    {
        public int LevelCap => _levelCap;
        public int LevelsPerTier => _levelsPerTier;
        public int GlossFromLevel => _glossFromLevel;
        public int GlossToLevel => _glossToLevel;
        public float GlossAlpha => _glossAlpha;
        public float OutlineWidth => _outlineWidth;
        public float SmallOutlineWidth => _smallOutlineWidth;
        public Color OutlineColor => _outlineColor;
        public float MergeGatherEnd => _mergeGatherEnd;
        public float MergeEmergeStart => _mergeEmergeStart;
        public float MergeMinScale => _mergeMinScale;
        public IReadOnlyList<LevelBadgePalette> Palettes => _palettes;
        public IReadOnlyList<LevelBadgeTier> Tiers => _tiers;

        [Header("Levels")]
        [SerializeField, Min(1)] private int _levelCap = 100;
        [SerializeField, Min(1)] private int _levelsPerTier = 10;
        [SerializeField] private List<int> _colorLevels = new List<int>();
        [SerializeField] private List<int> _smallPartLevels = new List<int>();

        [Header("Look")]
        [SerializeField] private int _glossFromLevel = 14;
        [SerializeField] private int _glossToLevel = 70;
        [SerializeField, Range(0f, 1f)] private float _glossAlpha = 0.28f;
        [SerializeField, Min(0f)] private float _outlineWidth = 1.6f;
        [SerializeField, Min(0f)] private float _smallOutlineWidth = 2.6f;
        [SerializeField] private Color _outlineColor = new Color32(0x13, 0x16, 0x1E, 0xFF);

        [Header("Merge on a round level")]
        [SerializeField, Range(0f, 1f)] private float _mergeGatherEnd = 0.6f;
        [SerializeField, Range(0f, 1f)] private float _mergeEmergeStart = 0.45f;
        [SerializeField, Range(0f, 1f)] private float _mergeMinScale = 0.3f;

        [Header("Data")]
        [SerializeField] private List<LevelBadgePalette> _palettes = new List<LevelBadgePalette>();
        [SerializeField] private List<LevelBadgeTier> _tiers = new List<LevelBadgeTier>();

        public Color GetBackground(int level)
        {
            return _palettes[GetTierIndex(level)].Background;
        }

        public bool IsRoundLevel(int level)
        {
            return level <= _levelCap && level % _levelsPerTier == 0;
        }

        public int GetTierIndex(int level)
        {
            return ClampLevel(level) / _levelsPerTier;
        }

        public int GetPassedColorLevels(int level)
        {
            var step = ClampLevel(level) % _levelsPerTier;

            return _colorLevels.Count(colorLevel => colorLevel <= step);
        }

        public int GetSmallPartsCount(int level)
        {
            var step = ClampLevel(level) % _levelsPerTier;

            return _smallPartLevels.Count(smallPartLevel => smallPartLevel <= step);
        }

        private int ClampLevel(int level)
        {
            return Mathf.Min(level, _levelCap);
        }
    }
}
