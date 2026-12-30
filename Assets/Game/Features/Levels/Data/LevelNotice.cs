using System.Collections.Generic;

namespace Features.Levels.Data
{
    public class LevelNotice
    {
        public int Experience { get; }

        public IReadOnlyList<LevelUp> LevelUps { get; }

        public LevelNotice(int experience, IReadOnlyList<LevelUp> levelUps)
        {
            Experience = experience;
            LevelUps = levelUps;
        }
    }
}
