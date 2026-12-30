using System;
using Shared.Economy;

namespace Features.Levels.Services
{
    public static class LevelMath
    {
        public const int FirstLevel = 1;

        public static int GetStakeExperience(Money stake, double factor, double exponent, double multiplier)
        {
            var units = (double)stake.Cents / MoneyMath.CentsPerUnit;
            var experience = factor * Math.Pow(units, exponent) * multiplier;

            return (int)Math.Round(experience, MidpointRounding.AwayFromZero);
        }

        public static long GetTotalExperience(int level, double factor, double exponent)
        {
            var experience = factor * Math.Pow(level - FirstLevel, exponent);

            return (long)Math.Round(experience, MidpointRounding.AwayFromZero);
        }

        public static int GetLevel(long totalExperience, double factor, double exponent)
        {
            var level = FirstLevel + (int)Math.Pow(totalExperience / factor, 1d / exponent);

            while (level > FirstLevel && GetTotalExperience(level, factor, exponent) > totalExperience)
            {
                level--;
            }

            while (GetTotalExperience(level + 1, factor, exponent) <= totalExperience)
            {
                level++;
            }

            return level;
        }
    }
}
