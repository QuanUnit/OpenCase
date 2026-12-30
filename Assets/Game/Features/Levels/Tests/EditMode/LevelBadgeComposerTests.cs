using System.Linq;
using Features.Levels.Configs;
using Features.Levels.Data;
using Features.Levels.Services;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Features.Levels.Tests.EditMode
{
    public class LevelBadgeComposerTests
    {
        private const string ConfigPath = "Assets/Game/Features/Levels/Content/Configs/LevelBadgeConfig.asset";
        private const float Tolerance = 0.0001f;

        private LevelBadgeConfig _config;

        [SetUp]
        public void SetUp()
        {
            _config = AssetDatabase.LoadAssetAtPath<LevelBadgeConfig>(ConfigPath);
        }

        [Test]
        public void Content_TiersAndPalettes_Eleven()
        {
            Assert.AreEqual(11, _config.Tiers.Count);
            Assert.AreEqual(11, _config.Palettes.Count);
        }

        [Test]
        public void Content_NeighbourLevels_Differ()
        {
            for (var level = 1; level < _config.LevelCap; level++)
            {
                Assert.IsFalse(AreSame(Compose(level), Compose(level + 1)), $"Levels {level} and {level + 1} look the same");
            }
        }

        [TestCase(101)]
        [TestCase(137)]
        public void Compose_AboveCap_SameAsCap(int level)
        {
            Assert.IsTrue(AreSame(Compose(100), Compose(level)));
        }

        [Test]
        public void Compose_RoundLevel_HasNoSmallParts()
        {
            for (var tierIndex = 1; tierIndex <= 10; tierIndex++)
            {
                Assert.AreEqual(_config.Tiers[tierIndex].Parts.Count, Compose(tierIndex * 10).Shapes.Count);
            }
        }

        [TestCase(22, 0)]
        [TestCase(23, 1)]
        [TestCase(26, 2)]
        [TestCase(29, 3)]
        public void Compose_SmallParts_AppearOnThirdSixthNinth(int level, int expectedGroups)
        {
            var tier = _config.Tiers[2];
            var expected = expectedGroups == 0 ? 0 : tier.Small[expectedGroups - 1].Parts.Count;

            Assert.AreEqual(expected, Compose(level).Shapes.Count - tier.Parts.Count);
        }

        [Test]
        public void Compose_CenterColor_ChangesOnlyOnRoundLevel()
        {
            var expected = GetColors(60, LevelBadgeRole.Center);

            for (var level = 61; level < 70; level++)
            {
                Assert.AreEqual(expected, GetColors(level, LevelBadgeRole.Center));
            }

            Assert.AreNotEqual(expected[0], GetColors(70, LevelBadgeRole.Center)[0]);
        }

        [Test]
        public void Compose_ColorStep_RecolorsOnlyItsParts()
        {
            var before = Compose(20);
            var after = Compose(21);
            var parts = _config.Tiers[2].Parts;

            for (var index = 0; index < parts.Count; index++)
            {
                var isChanged = before.Shapes[index].Color != after.Shapes[index].Color;

                Assert.AreEqual(parts[index].ColorStep == 0, isChanged);
            }
        }

        [Test]
        public void Compose_AfterSixty_TrimOfWingsChangesOnlyOnRoundLevel()
        {
            for (var tierLevel = 60; tierLevel < 90; tierLevel += 10)
            {
                var expected = GetColors(tierLevel, LevelBadgeRole.Trim);

                for (var level = tierLevel + 1; level < tierLevel + 10; level++)
                {
                    Assert.AreEqual(expected, GetColors(level, LevelBadgeRole.Trim));
                }
            }
        }

        [Test]
        public void GetGloss_GrowsFromFourteenthToSeventieth()
        {
            Assert.AreEqual(0f, LevelBadgeComposer.GetGloss(_config, 13));
            Assert.Greater(LevelBadgeComposer.GetGloss(_config, 40), 0f);
            Assert.AreEqual(0.28f, LevelBadgeComposer.GetGloss(_config, 70), Tolerance);
            Assert.AreEqual(0.28f, LevelBadgeComposer.GetGloss(_config, 120), Tolerance);
        }

        [Test]
        public void ComposeMerge_StartAndEnd_MatchNeighbourLevels()
        {
            for (var level = 10; level <= _config.LevelCap; level += 10)
            {
                Assert.IsTrue(HasSameShapes(Compose(level - 1), ComposeMerge(level, 0f)), $"Start of {level}");
                Assert.IsTrue(HasSameShapes(Compose(level), ComposeMerge(level, 1f)), $"End of {level}");
            }
        }

        [TestCase(20, true)]
        [TestCase(21, false)]
        [TestCase(100, true)]
        [TestCase(110, false)]
        public void IsRoundLevel_OnlyTensUpToCap(int level, bool expected)
        {
            Assert.AreEqual(expected, _config.IsRoundLevel(level));
        }

        private Color[] GetColors(int level, LevelBadgeRole role)
        {
            var parts = _config.Tiers[_config.GetTierIndex(level)].Parts;
            var drawing = Compose(level);

            return Enumerable.Range(0, parts.Count).Where(index => parts[index].Role == role).Select(index => drawing.Shapes[index].Color).ToArray();
        }

        private LevelBadgeDrawing Compose(int level)
        {
            var drawing = new LevelBadgeDrawing();
            LevelBadgeComposer.Compose(_config, level, drawing);

            return drawing;
        }

        private LevelBadgeDrawing ComposeMerge(int level, float normalized)
        {
            var drawing = new LevelBadgeDrawing();
            LevelBadgeComposer.ComposeMerge(_config, level, normalized, drawing);

            return drawing;
        }

        private bool AreSame(LevelBadgeDrawing first, LevelBadgeDrawing second)
        {
            return first.Points.SequenceEqual(second.Points) == true && first.Shapes.Select(shape => shape.Color).SequenceEqual(second.Shapes.Select(shape => shape.Color)) == true;
        }

        private bool HasSameShapes(LevelBadgeDrawing first, LevelBadgeDrawing second)
        {
            if (first.Shapes.Count != second.Shapes.Count)
            {
                return false;
            }

            return first.Points.All(point => second.Points.Any(other => Vector2.Distance(point, other) < Tolerance));
        }
    }
}
