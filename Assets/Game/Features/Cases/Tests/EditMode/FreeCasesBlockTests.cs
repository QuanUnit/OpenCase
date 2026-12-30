using System.Collections.Generic;
using System.Linq;
using Features.Cases.Configs;
using Features.Cases.Data;
using Features.Cases.UI.Panels;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Features.Cases.Tests.EditMode
{
    public class FreeCasesBlockTests
    {
        private const string PrefabPath = "Assets/Game/Features/Cases/Content/Prefabs/FreeCasesBlock.prefab";

        private readonly List<Object> _createdObjects = new List<Object>();

        private FreeCasesBlock _block;

        [SetUp]
        public void SetUp()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            var instance = Object.Instantiate(prefab);
            _createdObjects.Add(instance);
            _block = instance.GetComponent<FreeCasesBlock>();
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
        public void SetItems_Empty_HidesBlock()
        {
            SetItems("Case_A");
            SetItems();

            Assert.That(_block.gameObject.activeSelf, Is.False);
        }

        [Test]
        public void SetItems_ThenFewer_ReusesViews()
        {
            SetItems("Case_A", "Case_B");
            var views = _block.GetComponentsInChildren<FreeCaseView>(true);

            SetItems("Case_C");

            var reusedViews = _block.GetComponentsInChildren<FreeCaseView>(true);
            Assert.That(reusedViews, Is.EqualTo(views));
            Assert.That(reusedViews.Count(view => view.gameObject.activeSelf), Is.EqualTo(1));
            Assert.That(reusedViews[0].CaseId, Is.EqualTo(new CaseId("Case_C")));
        }

        private void SetItems(params string[] ids)
        {
            var items = ids.Select(id => new FreeCaseOpenings(new CaseId(id), 1)).ToList();

            _block.SetItems(items, CreateCase, caseConfig => default);
        }

        private CaseConfig CreateCase(CaseId caseId)
        {
            var caseConfig = ScriptableObject.CreateInstance<CaseConfig>();
            caseConfig.Id = caseId;
            _createdObjects.Add(caseConfig);

            return caseConfig;
        }
    }
}
