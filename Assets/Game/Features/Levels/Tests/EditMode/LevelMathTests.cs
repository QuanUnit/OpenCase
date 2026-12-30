using Features.Levels.Services;
using NUnit.Framework;
using Shared.Economy;

namespace Features.Levels.Tests.EditMode
{
    public class LevelMathTests
    {
        private const double ExperienceFactor = 10d;
        private const double ExperienceExponent = 0.5d;
        private const double LevelFactor = 150d;
        private const double LevelExponent = 2.5d;

        [TestCase(0, 0)]
        [TestCase(9, 3)]
        [TestCase(33, 6)]
        [TestCase(100, 10)]
        [TestCase(500, 22)]
        [TestCase(2500, 50)]
        [TestCase(5000, 71)]
        [TestCase(10000, 100)]
        [TestCase(50000, 224)]
        [TestCase(115000, 339)]
        public void GetStakeExperience_Cents_ReturnsExpected(long cents, int expected)
        {
            Assert.AreEqual(expected, LevelMath.GetStakeExperience(new Money(cents), ExperienceFactor, ExperienceExponent, 1d));
        }

        [TestCase(1, 0)]
        [TestCase(2, 150)]
        [TestCase(5, 4800)]
        [TestCase(10, 36450)]
        [TestCase(20, 236034)]
        [TestCase(30, 679339)]
        [TestCase(40, 1424796)]
        [TestCase(50, 2521050)]
        [TestCase(100, 14627808)]
        public void GetTotalExperience_Level_ReturnsExpected(int level, long expected)
        {
            Assert.AreEqual(expected, LevelMath.GetTotalExperience(level, LevelFactor, LevelExponent));
        }

        [Test]
        public void GetLevel_AtThreshold_ReturnsLevelAndOneLessReturnsPrevious()
        {
            for (var level = 2; level <= 200; level++)
            {
                var threshold = LevelMath.GetTotalExperience(level, LevelFactor, LevelExponent);

                Assert.AreEqual(level, LevelMath.GetLevel(threshold, LevelFactor, LevelExponent));
                Assert.AreEqual(level - 1, LevelMath.GetLevel(threshold - 1, LevelFactor, LevelExponent));
            }
        }

        [Test]
        public void GetLevel_Zero_ReturnsFirst()
        {
            Assert.AreEqual(1, LevelMath.GetLevel(0, LevelFactor, LevelExponent));
        }
    }
}
