using System.Collections.Generic;
using System.Linq;
using Features.Cases.Configs;
using Features.Cases.Data;
using Features.Cases.Services;
using NUnit.Framework;
using UnityEngine;

namespace Features.Cases.Tests.EditMode
{
    public class FreeCaseOpeningsServiceTests
    {
        private readonly List<Object> _createdObjects = new List<Object>();
        private readonly CaseId _cheap = new CaseId("Case_Cheap");
        private readonly CaseId _middle = new CaseId("Case_Middle");
        private readonly CaseId _expensive = new CaseId("Case_Expensive");

        private FakeCasesDatabaseService _casesDatabase;
        private FreeCaseOpeningsService _service;
        private int _changedCount;

        [SetUp]
        public void SetUp()
        {
            _casesDatabase = new FakeCasesDatabaseService();
            AddCase(_cheap, 1f);
            AddCase(_middle, 3.2f);
            AddCase(_expensive, 50f);

            _service = new FreeCaseOpeningsService(_casesDatabase);
            _changedCount = 0;
            _service.Changed += () => _changedCount++;
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var createdObject in _createdObjects)
            {
                Object.DestroyImmediate(createdObject);
            }

            _createdObjects.Clear();
        }

        [Test]
        public void Add_SameCaseTwice_SumsCount()
        {
            _service.Add(_cheap, 1);
            _service.Add(_cheap, 2);

            Assert.That(_service.GetCount(_cheap), Is.EqualTo(3));
            Assert.That(_service.Items.Count, Is.EqualTo(1));
            Assert.That(_service.TotalCount, Is.EqualTo(3));
        }

        [Test]
        public void Items_KeepOrderOfFirstAdd()
        {
            _service.Add(_expensive, 1);
            _service.Add(_cheap, 1);
            _service.Add(_expensive, 1);

            Assert.That(_service.Items.Select(item => item.CaseId), Is.EqualTo(new[] { _expensive, _cheap }));
        }

        [Test]
        public void TrySpend_Exact_RemovesItem()
        {
            _service.Add(_cheap, 2);
            _changedCount = 0;

            var isSpent = _service.TrySpend(_cheap, 2);

            Assert.That(isSpent, Is.True);
            Assert.That(_service.Items, Is.Empty);
            Assert.That(_service.GetCount(_cheap), Is.EqualTo(0));
            Assert.That(_changedCount, Is.EqualTo(1));
        }

        [Test]
        public void TrySpend_MoreThanHave_ReturnsFalseAndChangesNothing()
        {
            _service.Add(_cheap, 1);
            _changedCount = 0;

            Assert.That(_service.TrySpend(_cheap, 2), Is.False);
            Assert.That(_service.TrySpend(_middle, 1), Is.False);
            Assert.That(_service.GetCount(_cheap), Is.EqualTo(1));
            Assert.That(_changedCount, Is.EqualTo(0));
        }

        [Test]
        public void Restore_UnknownCase_ReplacedByClosestPrice()
        {
            _service.Restore(new[] { new FreeCaseOpeningsRecord(new CaseId("Case_Removed"), 2, 3f) });

            Assert.That(_service.GetCount(_middle), Is.EqualTo(2));
            Assert.That(_service.Items.Count, Is.EqualTo(1));
        }

        [Test]
        public void Restore_UnknownAndKnownSameTarget_Merges()
        {
            _service.Restore(new[]
            {
                new FreeCaseOpeningsRecord(_middle, 1, 3.2f),
                new FreeCaseOpeningsRecord(new CaseId("Case_Removed"), 2, 3f)
            });

            Assert.That(_service.GetCount(_middle), Is.EqualTo(3));
            Assert.That(_service.Items.Count, Is.EqualTo(1));
        }

        [Test]
        public void Restore_NonPositiveCount_Ignored()
        {
            _service.Restore(new[]
            {
                new FreeCaseOpeningsRecord(_cheap, 0, 1f),
                new FreeCaseOpeningsRecord(_middle, -3, 3.2f)
            });

            Assert.That(_service.Items, Is.Empty);
        }

        [Test]
        public void Restore_ReplacesPreviousItemsAndRaisesChangedOnce()
        {
            _service.Add(_cheap, 5);
            _changedCount = 0;

            _service.Restore(new[]
            {
                new FreeCaseOpeningsRecord(_middle, 1, 3.2f),
                new FreeCaseOpeningsRecord(_expensive, 1, 50f)
            });

            Assert.That(_service.GetCount(_cheap), Is.EqualTo(0));
            Assert.That(_service.TotalCount, Is.EqualTo(2));
            Assert.That(_changedCount, Is.EqualTo(1));
        }

        [Test]
        public void CreateRecordsThenRestore_RestoresSameItems()
        {
            _service.Add(_expensive, 1);
            _service.Add(_middle, 4);
            var records = _service.CreateRecords();
            var restored = new FreeCaseOpeningsService(_casesDatabase);

            restored.Restore(records);

            Assert.That(records.Select(record => record.Price), Is.EqualTo(new[] { 50f, 3.2f }));
            Assert.That(restored.Items, Is.EqualTo(_service.Items));
        }

        [Test]
        public void Reset_RemovesEverythingAndRaisesChangedOnce()
        {
            _service.Add(_cheap, 1);
            _service.Add(_middle, 1);
            _changedCount = 0;

            _service.Reset();

            Assert.That(_service.TotalCount, Is.EqualTo(0));
            Assert.That(_changedCount, Is.EqualTo(1));
        }

        private void AddCase(CaseId id, float price)
        {
            var caseConfig = ScriptableObject.CreateInstance<CaseConfig>();
            caseConfig.Id = id;
            caseConfig.Price = price;
            _createdObjects.Add(caseConfig);
            _casesDatabase.Add(caseConfig);
        }
    }
}
