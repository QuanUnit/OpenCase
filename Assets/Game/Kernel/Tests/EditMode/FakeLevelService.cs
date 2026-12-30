using System;
using System.Collections.Generic;
using Features.Levels.Data;
using Features.Levels.Services;

namespace Kernel.Tests.EditMode
{
    public class FakeLevelService : ILevelService
    {
        public event Action<int> ExperienceGained;
        public event Action<IReadOnlyList<LevelUp>> LevelsGained;
        public event Action Changed;

        public int ResetCalls { get; private set; }

        public int Level => 1;

        public long LevelExperience => 0L;

        public long LevelExperienceSize => 0L;

        public LevelReward GetReward(int level)
        {
            return default;
        }

        public void AddExperience(int amount)
        {
            ExperienceGained?.Invoke(amount);
            LevelsGained?.Invoke(new List<LevelUp>());
        }

        public LevelsSnapshot CreateSnapshot()
        {
            return default;
        }

        public void Restore(LevelsSnapshot snapshot)
        {
        }

        public void Reset()
        {
            ResetCalls++;

            Changed?.Invoke();
        }
    }
}
