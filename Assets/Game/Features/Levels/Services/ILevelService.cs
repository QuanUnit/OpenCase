using System;
using System.Collections.Generic;
using Features.Levels.Data;

namespace Features.Levels.Services
{
    public interface ILevelService
    {
        public event Action<int> ExperienceGained;

        public event Action<IReadOnlyList<LevelUp>> LevelsGained;

        public event Action Changed;

        public int Level { get; }

        public long LevelExperience { get; }

        public long LevelExperienceSize { get; }

        public LevelReward GetReward(int level);

        public void AddExperience(int amount);

        public LevelsSnapshot CreateSnapshot();

        public void Restore(LevelsSnapshot snapshot);

        public void Reset();
    }
}
