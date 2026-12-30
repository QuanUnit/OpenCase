using System;
using System.Collections.Generic;
using UnityEngine;

namespace Features.Levels.Data
{
    [Serializable]
    public class LevelBadgePart
    {
        public LevelBadgeRole Role => _role;
        public float Shade => _shade;
        public int ColorStep => _colorStep;
        public int ColorSpan => _colorSpan;
        public bool IsGlossy => _isGlossy;
        public bool IsOutlined => _isOutlined;
        public bool IsMergeResult => _isMergeResult;
        public IReadOnlyList<Vector2> Points => _points;

        [SerializeField] private LevelBadgeRole _role;
        [SerializeField, Range(0f, 1f)] private float _shade;
        [SerializeField, Min(-1)] private int _colorStep;
        [SerializeField, Min(0)] private int _colorSpan;
        [SerializeField] private bool _isGlossy;
        [SerializeField] private bool _isOutlined;
        [SerializeField] private bool _isMergeResult;
        [SerializeField] private List<Vector2> _points = new List<Vector2>();
    }
}
