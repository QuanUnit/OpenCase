using System;
using UnityEngine;

namespace Features.Levels.Data
{
    [Serializable]
    public class LevelUpLook
    {
        public LevelUpSizes Landscape => _landscape;
        public LevelUpSizes Portrait => _portrait;
        public float GlowAlpha => _glowAlpha;
        public float RaysAlpha => _raysAlpha;
        public float BadgeStartScale => _badgeStartScale;
        public float TitleStartScale => _titleStartScale;
        public float SettleDuration => _settleDuration;
        public float RewardDelay => _rewardDelay;

        [SerializeField] private LevelUpSizes _landscape = new LevelUpSizes();
        [SerializeField] private LevelUpSizes _portrait = new LevelUpSizes();
        [SerializeField, Range(0f, 1f)] private float _glowAlpha;
        [SerializeField, Range(0f, 1f)] private float _raysAlpha;
        [SerializeField, Min(1f)] private float _badgeStartScale = 1f;
        [SerializeField, Min(1f)] private float _titleStartScale = 1f;
        [SerializeField, Min(0f)] private float _settleDuration = 0.3f;
        [SerializeField, Min(0f)] private float _rewardDelay = 0.16f;
    }
}
