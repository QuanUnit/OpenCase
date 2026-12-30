using System.Collections.Generic;

namespace Features.Levels.Data
{
    public class LevelUpRequest
    {
        public IReadOnlyList<LevelUp> LevelUps { get; }

        public LevelUp Last => LevelUps[LevelUps.Count - 1];

        public LevelUpRequest(IReadOnlyList<LevelUp> levelUps)
        {
            LevelUps = levelUps;
        }
    }
}
