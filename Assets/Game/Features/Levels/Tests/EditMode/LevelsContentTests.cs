using System.Linq;
using Features.Cases.Configs;
using Features.Levels.Configs;
using NUnit.Framework;
using Shared.Economy.Stakes;
using UnityEditor;

namespace Features.Levels.Tests.EditMode
{
    public class LevelsContentTests
    {
        private const string ConfigPath = "Assets/Game/Features/Levels/Content/Configs/LevelsConfig.asset";
        private const string CasesConfigPath = "Assets/Game/Features/Cases/Content/Configs/AllCasesConfig.asset";

        private LevelsConfig _config;

        [SetUp]
        public void SetUp()
        {
            _config = AssetDatabase.LoadAssetAtPath<LevelsConfig>(ConfigPath);
        }

        [Test]
        public void Config_RewardsCount_CoversLevelsTwoToSixty()
        {
            Assert.AreEqual(59, _config.Rewards.Count);
            Assert.AreEqual(51, _config.RepeatFromLevel);
        }

        [Test]
        public void Config_Rewards_CasesExistInCatalog()
        {
            var casesConfig = AssetDatabase.LoadAssetAtPath<AllCasesConfig>(CasesConfigPath);
            var caseIds = casesConfig.CategoriesMap.SelectMany(pair => pair.Value).Select(caseConfig => caseConfig.Id.Value).ToList();

            CollectionAssert.IsSubsetOf(_config.Rewards.Select(reward => reward.CaseId.Value).Distinct().ToList(), caseIds);
            Assert.That(_config.Rewards.Select(reward => reward.Openings), Is.All.GreaterThanOrEqualTo(1));
        }

        [Test]
        public void Config_Rewards_NeighboursDiffer()
        {
            for (var index = 1; index < _config.Rewards.Count; index++)
            {
                Assert.AreNotEqual(_config.Rewards[index - 1].CaseId.Value, _config.Rewards[index].CaseId.Value);
            }
        }

        [Test]
        public void Config_Formula_MatchesDesign()
        {
            Assert.AreEqual(10f, _config.ExperienceFactor);
            Assert.AreEqual(0.5f, _config.ExperienceExponent);
            Assert.AreEqual(150f, _config.LevelFactor);
            Assert.AreEqual(2.5f, _config.LevelExponent);
            Assert.AreEqual(1f, _config.GetMultiplier(StakeSource.Case));
            Assert.AreEqual(1f, _config.GetMultiplier(StakeSource.Upgrade));
            Assert.AreEqual(1f, _config.GetMultiplier(StakeSource.Contract));
        }
    }
}
