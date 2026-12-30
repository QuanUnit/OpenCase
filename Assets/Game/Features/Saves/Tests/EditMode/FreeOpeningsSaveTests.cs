using System.Collections.Generic;
using Features.Cases.Configs;
using Features.Cases.Data;
using Features.Cases.Services;
using Features.Cases.Tests.EditMode;
using Features.Saves.Data;
using Features.Saves.Services;
using Features.Saves.Services.Sections;
using NUnit.Framework;
using UnityEngine;

namespace Features.Saves.Tests.EditMode
{
    public class FreeOpeningsSaveTests
    {
        private readonly CaseId _caseId = new CaseId("Case_A");

        private CaseConfig _caseConfig;
        private FakeCasesDatabaseService _casesDatabase;
        private FreeCaseOpeningsService _service;
        private FreeOpeningsSave _save;

        [SetUp]
        public void SetUp()
        {
            _caseConfig = ScriptableObject.CreateInstance<CaseConfig>();
            _caseConfig.Id = _caseId;
            _caseConfig.Price = 2.5f;
            _casesDatabase = new FakeCasesDatabaseService();
            _casesDatabase.Add(_caseConfig);
            _service = new FreeCaseOpeningsService(_casesDatabase);
            _save = new FreeOpeningsSave(_service);
        }

        [TearDown]
        public void TearDown()
        {
            _save.Dispose();
            Object.DestroyImmediate(_caseConfig);
        }

        [Test]
        public void WriteThenRead_RestoresSameItems()
        {
            _service.Add(_caseId, 3);
            var data = new GameSaveData();

            _save.Write(data);
            _service.Reset();
            _save.Read(data);

            Assert.AreEqual("Case_A", data.FreeOpenings[0].CaseId);
            Assert.AreEqual(2.5f, data.FreeOpenings[0].Price);
            Assert.AreEqual(3, _service.GetCount(_caseId));
        }

        [Test]
        public void Read_NullSection_Resets()
        {
            _service.Add(_caseId, 3);

            _save.Read(new GameSaveData());

            Assert.AreEqual(0, _service.TotalCount);
        }

        [Test]
        public void Read_NullRecord_Skipped()
        {
            _save.Read(new GameSaveData() { FreeOpenings = new List<FreeOpeningSaveData>() { null } });

            Assert.AreEqual(0, _service.TotalCount);
        }

        [Test]
        public void Changed_RequestsImmediateSave()
        {
            var urgencies = new List<SaveUrgency>();
            _save.Changed += urgencies.Add;

            _service.Add(_caseId, 1);

            Assert.AreEqual(new[] { SaveUrgency.Immediate }, urgencies);
        }
    }
}
