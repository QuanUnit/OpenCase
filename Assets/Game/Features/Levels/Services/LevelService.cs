using System;
using System.Collections.Generic;
using Features.Cases.Services;
using Features.Levels.Configs;
using Features.Levels.Data;
using Shared.Economy;
using Shared.Economy.Stakes;

namespace Features.Levels.Services
{
    public class LevelService : ILevelService, IDisposable
    {
        private const int FirstRewardLevel = LevelMath.FirstLevel + 1;

        private readonly LevelsConfig _config;
        private readonly IStakeNotifier _stakeNotifier;
        private readonly IFreeCaseOpeningsService _freeCaseOpeningsService;

        private long _totalExperience;
        private int _lastRewardedLevel = LevelMath.FirstLevel;

        public event Action<int> ExperienceGained;
        public event Action<IReadOnlyList<LevelUp>> LevelsGained;
        public event Action Changed;

        public int Level => _lastRewardedLevel;

        public long LevelExperience => Math.Max(_totalExperience - GetTotalExperience(Level), 0L);

        public long LevelExperienceSize => GetTotalExperience(Level + 1) - GetTotalExperience(Level);

        public LevelService(LevelsConfig config, IStakeNotifier stakeNotifier, IFreeCaseOpeningsService freeCaseOpeningsService)
        {
            _config = config;
            _stakeNotifier = stakeNotifier;
            _freeCaseOpeningsService = freeCaseOpeningsService;

            _stakeNotifier.Made += StakeMadeHandle;
        }

        public void Dispose()
        {
            _stakeNotifier.Made -= StakeMadeHandle;
        }

        public LevelReward GetReward(int level)
        {
            var lastLevel = FirstRewardLevel + _config.Rewards.Count - 1;

            if (level > lastLevel)
            {
                var repeatedLevelsCount = lastLevel - _config.RepeatFromLevel + 1;

                level = _config.RepeatFromLevel + (level - _config.RepeatFromLevel) % repeatedLevelsCount;
            }

            return _config.Rewards[level - FirstRewardLevel];
        }

        public void AddExperience(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            _totalExperience += amount;

            var levelUps = GrantMissingRewards();

            ExperienceGained?.Invoke(amount);

            if (levelUps.Count > 0)
            {
                LevelsGained?.Invoke(levelUps);
            }

            Changed?.Invoke();
        }

        public LevelsSnapshot CreateSnapshot()
        {
            return new LevelsSnapshot(_totalExperience, _lastRewardedLevel);
        }

        public void Restore(LevelsSnapshot snapshot)
        {
            _totalExperience = Math.Max(snapshot.TotalExperience, 0L);
            _lastRewardedLevel = Math.Max(snapshot.LastRewardedLevel, LevelMath.FirstLevel);

            GrantMissingRewards();

            Changed?.Invoke();
        }

        public void Reset()
        {
            _totalExperience = 0L;
            _lastRewardedLevel = LevelMath.FirstLevel;

            Changed?.Invoke();
        }

        private List<LevelUp> GrantMissingRewards()
        {
            var levelUps = new List<LevelUp>();
            var reachedLevel = LevelMath.GetLevel(_totalExperience, _config.LevelFactor, _config.LevelExponent);

            while (_lastRewardedLevel < reachedLevel)
            {
                _lastRewardedLevel++;

                var reward = GetReward(_lastRewardedLevel);

                _freeCaseOpeningsService.Add(reward.CaseId, reward.Openings);
                levelUps.Add(new LevelUp(_lastRewardedLevel, reward));
            }

            return levelUps;
        }

        private long GetTotalExperience(int level)
        {
            return LevelMath.GetTotalExperience(level, _config.LevelFactor, _config.LevelExponent);
        }

        private void StakeMadeHandle(StakeSource source, Money stake, int count)
        {
            var experience = LevelMath.GetStakeExperience(stake, _config.ExperienceFactor, _config.ExperienceExponent, _config.GetMultiplier(source));

            AddExperience(experience * count);
        }
    }
}
