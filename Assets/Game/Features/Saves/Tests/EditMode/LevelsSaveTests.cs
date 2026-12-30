using System.Collections.Generic;
using Features.Cases.Configs;
using Features.Cases.Data;
using Features.Cases.Services;
using Features.Cases.Tests.EditMode;
using Features.Levels.Configs;
using Features.Levels.Services;
using Features.Levels.Tests.EditMode;
using Features.Saves.Data;
using Features.Saves.Services;
using Features.Saves.Services.Sections;
using NUnit.Framework;
using Shared.Economy.Stakes;
using UnityEngine;

namespace Features.Saves.Tests.EditMode
{
    public class LevelsSaveTests
    {
        private readonly CaseId _savedCaseId = new CaseId("Case_A");
        private readonly CaseId _rewardCaseId = new CaseId("Case_10");
        private readonly List<Object> _createdObjects = new List<Object>();

        private FreeCaseOpeningsService _freeOpenings;
        private LevelService _service;
        private FreeOpeningsSave _freeOpeningsSave;
        private LevelsSave _save;

        [SetUp]
        public void SetUp()
        {
            var casesDatabase = new FakeCasesDatabaseService();
            casesDatabase.Add(CreateCase(_savedCaseId));
            casesDatabase.Add(CreateCase(_rewardCaseId));

            var config = new LevelsConfigBuilder().Build();
            _createdObjects.Add(config);

            _freeOpenings = new FreeCaseOpeningsService(casesDatabase);
            _service = new LevelService(config, new StakeNotifier(), _freeOpenings);
            _freeOpeningsSave = new FreeOpeningsSave(_freeOpenings);
            _save = new LevelsSave(_service);
        }

        [TearDown]
        public void TearDown()
        {
            _save.Dispose();
            _freeOpeningsSave.Dispose();
            _service.Dispose();

            foreach (var createdObject in _createdObjects)
            {
                Object.DestroyImmediate(createdObject);
            }

            _createdObjects.Clear();
        }

        [Test]
        public void WriteThenRead_RestoresSnapshot()
        {
            _service.AddExperience(200);
            var data = new GameSaveData();

            _save.Write(data);
            _service.Reset();
            _save.Read(data);

            Assert.AreEqual(200, data.Levels.TotalExperience);
            Assert.AreEqual(2, data.Levels.LastRewardedLevel);
            Assert.AreEqual(2, _service.Level);
            Assert.AreEqual(50, _service.LevelExperience);
        }

        [Test]
        public void Read_NullSection_Resets()
        {
            _service.AddExperience(200);

            _save.Read(new GameSaveData());

            Assert.AreEqual(1, _service.Level);
        }

        [Test]
        public void Changed_RequestsRegularSave()
        {
            var urgencies = new List<SaveUrgency>();
            _save.Changed += urgencies.Add;

            _service.AddExperience(1);

            Assert.AreEqual(new[] { SaveUrgency.Regular }, urgencies);
        }

        [Test]
        public void ReadBoth_LevelRewardMissing_AddedToRestoredOpenings()
        {
            var data = new GameSaveData()
            {
                FreeOpenings = new List<FreeOpeningSaveData>() { new FreeOpeningSaveData() { CaseId = _savedCaseId.Value, Count = 1, Price = 1f } },
                Levels = new LevelsSaveData() { TotalExperience = 36450, LastRewardedLevel = 9 }
            };

            _freeOpeningsSave.Read(data);
            _save.Read(data);

            Assert.AreEqual(10, _service.Level);
            Assert.AreEqual(1, _freeOpenings.GetCount(_savedCaseId));
            Assert.AreEqual(1, _freeOpenings.GetCount(_rewardCaseId));
        }

        private CaseConfig CreateCase(CaseId id)
        {
            var caseConfig = ScriptableObject.CreateInstance<CaseConfig>();
            caseConfig.Id = id;
            caseConfig.Price = 1f;
            _createdObjects.Add(caseConfig);

            return caseConfig;
        }
    }
}
