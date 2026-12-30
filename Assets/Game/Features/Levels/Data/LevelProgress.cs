namespace Features.Levels.Data
{
    public readonly struct LevelProgress
    {
        public int Level { get; }

        public long Experience { get; }

        public long ExperienceSize { get; }

        public LevelProgress(int level, long experience, long experienceSize)
        {
            Level = level;
            Experience = experience;
            ExperienceSize = experienceSize;
        }
    }
}
