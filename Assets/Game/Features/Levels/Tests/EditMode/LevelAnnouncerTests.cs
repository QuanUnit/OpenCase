using System.Collections.Generic;
using System.Linq;
using Features.Levels.Configs;
using Features.Levels.Data;
using Features.Levels.Services;
using NUnit.Framework;
using Shared.Economy.Stakes;
using Shared.Lifecycle;
using UnityEngine;

namespace Features.Levels.Tests.EditMode
{
    public class LevelAnnouncerTests
    {
        private LevelsConfig _config;
        private RevealGate _gate;
        private LevelService _levelService;
        private LevelAnnouncer _announcer;
        private List<LevelNotice> _notices;

        [SetUp]
        public void SetUp()
        {
            _config = new LevelsConfigBuilder().Build();
            _gate = new RevealGate();
            _levelService = new LevelService(_config, new StakeNotifier(), new FakeFreeCaseOpeningsService());
            _announcer = new LevelAnnouncer(_levelService, _gate);
            _notices = new List<LevelNotice>();
            _announcer.Ready += _notices.Add;
        }

        [TearDown]
        public void TearDown()
        {
            _announcer.Dispose();
            _levelService.Dispose();
            Object.DestroyImmediate(_config);
        }

        [Test]
        public void Tick_GateClosed_DoesNotFire()
        {
            _gate.Hold();
            _levelService.AddExperience(200);

            _announcer.Tick();

            Assert.IsEmpty(_notices);
        }

        [Test]
        public void Tick_GateOpened_FiresOnceWithSummedExperienceAndAllLevelUps()
        {
            var hold = _gate.Hold();
            _levelService.AddExperience(200);
            _levelService.AddExperience(4600);
            hold.Dispose();

            _announcer.Tick();
            _announcer.Tick();

            Assert.AreEqual(1, _notices.Count);
            Assert.AreEqual(4800, _notices[0].Experience);
            Assert.AreEqual(new[] { 2, 3, 4, 5 }, _notices[0].LevelUps.Select(levelUp => levelUp.Level));
        }

        [Test]
        public void Tick_ExperienceWithoutLevel_FiresWithoutLevelUps()
        {
            _levelService.AddExperience(10);

            _announcer.Tick();

            Assert.AreEqual(1, _notices.Count);
            Assert.IsEmpty(_notices[0].LevelUps);
        }

        [Test]
        public void Tick_NothingGained_DoesNotFire()
        {
            _announcer.Tick();

            Assert.IsEmpty(_notices);
        }

        [Test]
        public void Announced_GateClosed_KeepsPreviousProgressUntilTick()
        {
            _levelService.AddExperience(10);
            _announcer.Tick();

            var hold = _gate.Hold();
            _levelService.AddExperience(200);
            _announcer.Tick();

            Assert.AreEqual(1, _announcer.Announced.Level);
            Assert.AreEqual(10, _announcer.Announced.Experience);

            hold.Dispose();
            _announcer.Tick();

            Assert.AreEqual(2, _announcer.Announced.Level);
            Assert.AreEqual(_levelService.LevelExperience, _announcer.Announced.Experience);
            Assert.AreEqual(_levelService.LevelExperienceSize, _announcer.Announced.ExperienceSize);
        }

        [Test]
        public void Announced_AfterRestoreAndReset_FollowsService()
        {
            _levelService.Restore(new LevelsSnapshot(200, 2));

            Assert.AreEqual(2, _announcer.Announced.Level);

            _levelService.Reset();

            Assert.AreEqual(1, _announcer.Announced.Level);
        }

        [Test]
        public void Tick_RaisesAnnouncedChangedBeforeReady()
        {
            var calls = new List<string>();
            _announcer.AnnouncedChanged += () => calls.Add($"Announced {_announcer.Announced.Level}");
            _announcer.Ready += notice => calls.Add("Ready");
            _levelService.AddExperience(200);

            _announcer.Tick();

            Assert.AreEqual(new[] { "Announced 2", "Ready" }, calls);
        }

        [Test]
        public void Clear_DropsPending()
        {
            _levelService.AddExperience(200);

            _announcer.Clear();
            _announcer.Tick();

            Assert.IsEmpty(_notices);
        }
    }
}
