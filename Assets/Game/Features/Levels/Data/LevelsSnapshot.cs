namespace Features.Levels.Data
{
    public readonly struct LevelsSnapshot
    {
        public long TotalExperience { get; }

        public int LastRewardedLevel { get; }

        public LevelsSnapshot(long totalExperience, int lastRewardedLevel)
        {
            TotalExperience = totalExperience;
            LastRewardedLevel = lastRewardedLevel;
        }
    }
}
