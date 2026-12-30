using System.Collections.Generic;
using Features.Cases.Configs;
using Features.Cases.Data;
using Features.Cases.UI.Panels;
using NUnit.Framework;
using QCore.Tools.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace Features.Cases.Tests.EditMode
{
    public class CasesSubPanelTests
    {
        private const string PrefabsFolder = "Assets/Game/Features/Cases/Content/Prefabs/";
        private const string DestroyErrorMessage = "Destroy may not be called from edit mode! Use DestroyImmediate instead.\nDestroying an object in edit mode destroys it permanently.";

        private readonly List<Object> _createdObjects = new List<Object>();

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
        public void ClearCasesViews_ForeignChildInContent_DestroysOnlyCreatedViews()
        {
            var content = CreateGameObject("Content").transform;
            var foreignChild = CreateGameObject("Foreign").transform;
            foreignChild.SetParent(content);
            var panel = CreatePanel(content);
            panel.CreateCasesViews(CreateCasesData("Case_A"), caseConfig => default);

            LogAssert.Expect(LogType.Error, DestroyErrorMessage);
            LogAssert.Expect(LogType.Error, DestroyErrorMessage);
            panel.ClearCasesViews();

            Assert.That(foreignChild.parent, Is.EqualTo(content));
            LogAssert.NoUnexpectedReceived();
        }

        [Test]
        public void RequestOpenCase_RaisesCaseOpenClicked()
        {
            var panel = CreatePanel(CreateGameObject("Content").transform);
            var openedId = default(CaseId);
            panel.CaseOpenClicked += caseId => openedId = caseId;

            panel.RequestOpenCase(new CaseId("Case_A"));

            Assert.That(openedId, Is.EqualTo(new CaseId("Case_A")));
        }

        private CasesSubPanel CreatePanel(Transform content)
        {
            var panelObject = CreateGameObject("CasesSubPanel");
            panelObject.SetActive(false);
            var panel = panelObject.AddComponent<CasesSubPanel>();

            var serialized = new SerializedObject(panel);
            serialized.FindProperty("_casesCategoryTitlePrefab").objectReferenceValue = LoadPrefab("CategoryTitle").GetComponent<CasesCategoryTitle>();
            serialized.FindProperty("_caseViewPrefab").objectReferenceValue = LoadPrefab("CaseView").GetComponent<CaseView>();
            serialized.FindProperty("_casesGridPrefab").objectReferenceValue = LoadPrefab("CasesGrid");
            serialized.FindProperty("_viewport").objectReferenceValue = content;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            return panel;
        }

        private List<KeyValue<CasesCategory, List<CaseConfig>>> CreateCasesData(string id)
        {
            var caseConfig = ScriptableObject.CreateInstance<CaseConfig>();
            caseConfig.Id = new CaseId(id);
            _createdObjects.Add(caseConfig);

            return new List<KeyValue<CasesCategory, List<CaseConfig>>>
            {
                new KeyValue<CasesCategory, List<CaseConfig>>(new CasesCategory { Name = "Starter" }, new List<CaseConfig> { caseConfig })
            };
        }

        private GameObject LoadPrefab(string name)
        {
            return AssetDatabase.LoadAssetAtPath<GameObject>(PrefabsFolder + name + ".prefab");
        }

        private GameObject CreateGameObject(string name)
        {
            var result = new GameObject(name, typeof(RectTransform));
            _createdObjects.Add(result);

            return result;
        }
    }
}
