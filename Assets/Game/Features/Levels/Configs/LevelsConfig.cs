using System;
using System.Collections.Generic;
using Features.Levels.Data;
using Shared.Economy.Stakes;
using UnityEngine;

namespace Features.Levels.Configs
{
    [CreateAssetMenu(menuName = "Configs/Levels/" + nameof(LevelsConfig), fileName = nameof(LevelsConfig))]
    public class LevelsConfig : ScriptableObject
    {
        public float ExperienceFactor => _experienceFactor;
        public float ExperienceExponent => _experienceExponent;
        public float LevelFactor => _levelFactor;
        public float LevelExponent => _levelExponent;
        public IReadOnlyList<LevelReward> Rewards => _rewards;
        public int RepeatFromLevel => _repeatFromLevel;

        [Header("Experience for a stake")]
        [SerializeField, Min(0f)] private float _experienceFactor = 10f;
        [SerializeField, Range(0f, 1f)] private float _experienceExponent = 0.5f;
        [SerializeField, Min(0f)] private float _caseMultiplier = 1f;
        [SerializeField, Min(0f)] private float _upgradeMultiplier = 1f;
        [SerializeField, Min(0f)] private float _contractMultiplier = 1f;

        [Header("Experience for a level")]
        [SerializeField, Min(1f)] private float _levelFactor = 150f;
        [SerializeField, Min(1f)] private float _levelExponent = 2.5f;

        [Header("Rewards, the first one is for level 2")]
        [SerializeField] private List<LevelReward> _rewards = new List<LevelReward>();
        [SerializeField, Min(2)] private int _repeatFromLevel = 51;

        public float GetMultiplier(StakeSource source)
        {
            switch (source)
            {
                case StakeSource.Case:
                    return _caseMultiplier;
                case StakeSource.Upgrade:
                    return _upgradeMultiplier;
                case StakeSource.Contract:
                    return _contractMultiplier;
                default:
                    throw new ArgumentOutOfRangeException(nameof(source), source, null);
            }
        }
    }
}
