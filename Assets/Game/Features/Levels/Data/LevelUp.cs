namespace Features.Levels.Data
{
    public readonly struct LevelUp
    {
        public int Level { get; }

        public LevelReward Reward { get; }

        public LevelUp(int level, LevelReward reward)
        {
            Level = level;
            Reward = reward;
        }
    }
}
