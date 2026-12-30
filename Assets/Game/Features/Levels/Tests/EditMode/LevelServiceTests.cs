using System.Collections.Generic;
using System.Linq;
using Features.Levels.Configs;
using Features.Levels.Data;
using Features.Levels.Services;
using NUnit.Framework;
using Shared.Economy;
using Shared.Economy.Stakes;
using UnityEngine;

namespace Features.Levels.Tests.EditMode
{
    public class LevelServiceTests
    {
        private LevelsConfig _config;
        private StakeNotifier _stakeNotifier;
        private FakeFreeCaseOpeningsService _freeOpenings;
        private LevelService _service;
        private List<int> _gainedExperience;
        private List<IReadOnlyList<LevelUp>> _gainedLevels;
        private int _changedCount;

        [SetUp]
        public void SetUp()
        {
            Create(new LevelsConfigBuilder());
        }

        [TearDown]
        public void TearDown()
        {
            Destroy();
        }

        [Test]
        public void Level_NewPlayer_IsFirst()
        {
            Assert.AreEqual(1, _service.Level);
            Assert.AreEqual(0, _service.LevelExperience);
            Assert.AreEqual(150, _service.LevelExperienceSize);
        }

        [Test]
        public void Stake_FiveCases_AddsFiveSeparateStakes()
        {
            _stakeNotifier.Notify(StakeSource.Case, new Money(100), 5);

            Assert.AreEqual(new[] { 50 }, _gainedExperience);
            Assert.AreEqual(50, _service.LevelExperience);
            Assert.AreEqual(1, _changedCount);
        }

        [Test]
        public void Stake_CrossesSeveralLevels_GrantsEachReward()
        {
            _stakeNotifier.Notify(StakeSource.Case, new Money(10000), 48);

            Assert.AreEqual(5, _service.Level);
            Assert.AreEqual(0, _service.LevelExperience);
            Assert.AreEqual(1, _gainedLevels.Count);
            Assert.AreEqual(new[] { 2, 3, 4, 5 }, _gainedLevels[0].Select(levelUp => levelUp.Level));
            Assert.AreEqual(new[] { "Case_2", "Case_3", "Case_4", "Case_5" }, _freeOpenings.Added.Select(item => item.CaseId.Value));
        }

        [Test]
        public void Stake_LevelsGained_FiresAfterRewardsAddedAndBeforeChanged()
        {
            var log = new List<string>();
            _freeOpenings.Changed += () => log.Add("reward");
            _service.ExperienceGained += _ => log.Add("experience");
            _service.LevelsGained += _ => log.Add("levels");
            _service.Changed += () => log.Add("changed");

            _service.AddExperience(150);

            Assert.AreEqual(new[] { "reward", "experience", "levels", "changed" }, log);
        }

        [Test]
        public void Stake_UpgradeMultiplier_Applied()
        {
            Destroy();
            Create(new LevelsConfigBuilder().WithUpgradeMultiplier(2f));

            _stakeNotifier.Notify(StakeSource.Upgrade, new Money(100), 1);
            _stakeNotifier.Notify(StakeSource.Contract, new Money(100), 1);

            Assert.AreEqual(new[] { 20, 10 }, _gainedExperience);
        }

        [Test]
        public void Stake_AfterDispose_Ignored()
        {
            _service.Dispose();

            _stakeNotifier.Notify(StakeSource.Case, new Money(100), 1);

            Assert.IsEmpty(_gainedExperience);
        }

        [TestCase(2, 2)]
        [TestCase(60, 60)]
        [TestCase(61, 51)]
        [TestCase(70, 60)]
        [TestCase(71, 51)]
        [TestCase(105, 55)]
        public void GetReward_AfterTable_RepeatsLastTen(int level, int expectedLevel)
        {
            Assert.AreEqual($"Case_{expectedLevel}", _service.GetReward(level).CaseId.Value);
        }

        [Test]
        public void Restore_DoesNotGrantAgain()
        {
            _service.Restore(new LevelsSnapshot(36450, 10));

            Assert.AreEqual(10, _service.Level);
            Assert.IsEmpty(_freeOpenings.Added);
            Assert.IsEmpty(_gainedLevels);
        }

        [Test]
        public void Restore_CurveBecameEasier_GrantsMissingWithoutLevelsGained()
        {
            _service.Restore(new LevelsSnapshot(36450, 8));

            Assert.AreEqual(10, _service.Level);
            Assert.AreEqual(new[] { "Case_9", "Case_10" }, _freeOpenings.Added.Select(item => item.CaseId.Value));
            Assert.IsEmpty(_gainedLevels);
        }

        [Test]
        public void Restore_CurveBecameHarder_KeepsLevel()
        {
            _service.Restore(new LevelsSnapshot(150, 10));

            Assert.AreEqual(10, _service.Level);
            Assert.AreEqual(0, _service.LevelExperience);
        }

        [Test]
        public void Restore_NegativeValues_ClampedToStart()
        {
            _service.Restore(new LevelsSnapshot(-5, -3));

            Assert.AreEqual(1, _service.Level);
            Assert.AreEqual(0, _service.LevelExperience);
            Assert.IsEmpty(_freeOpenings.Added);
        }

        [Test]
        public void CreateSnapshot_AfterExperience_ContainsTotalAndRewardedLevel()
        {
            _service.AddExperience(200);

            var snapshot = _service.CreateSnapshot();

            Assert.AreEqual(200, snapshot.TotalExperience);
            Assert.AreEqual(2, snapshot.LastRewardedLevel);
        }

        [Test]
        public void Reset_ReturnsToFirstLevel()
        {
            _service.AddExperience(5000);

            _service.Reset();

            Assert.AreEqual(1, _service.Level);
            Assert.AreEqual(0, _service.LevelExperience);
        }

        [Test]
        public void AddExperience_Zero_ChangesNothing()
        {
            _service.AddExperience(0);

            Assert.IsEmpty(_gainedExperience);
            Assert.AreEqual(0, _changedCount);
        }

        private void Create(LevelsConfigBuilder builder)
        {
            _config = builder.Build();
            _stakeNotifier = new StakeNotifier();
            _freeOpenings = new FakeFreeCaseOpeningsService();
            _service = new LevelService(_config, _stakeNotifier, _freeOpenings);
            _gainedExperience = new List<int>();
            _gainedLevels = new List<IReadOnlyList<LevelUp>>();
            _changedCount = 0;

            _service.ExperienceGained += _gainedExperience.Add;
            _service.LevelsGained += _gainedLevels.Add;
            _service.Changed += () => _changedCount++;
        }

        private void Destroy()
        {
            _service.Dispose();
            Object.DestroyImmediate(_config);
        }
    }
}
