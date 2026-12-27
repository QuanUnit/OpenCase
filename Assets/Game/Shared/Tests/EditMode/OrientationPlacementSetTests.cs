using NUnit.Framework;
using Shared.UI.Layout.Orientation;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Shared.Tests.EditMode
{
    public class OrientationPlacementSetTests
    {
        private GameObject _root;
        private RectTransform _left;
        private RectTransform _right;
        private RectTransform _first;
        private RectTransform _second;
        private RectTransform _third;
        private RectTransform _static;
        private OrientationPlacementSet _set;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Root", typeof(RectTransform));
            _left = CreateChild("Left", _root.transform);
            _right = CreateChild("Right", _root.transform);
            _static = CreateChild("Static", _left);
            _first = CreateChild("First", _left);
            _second = CreateChild("Second", _left);
            _third = CreateChild("Third", _left);
            _first.sizeDelta = new Vector2(10f, 20f);

            _set = _root.AddComponent<OrientationPlacementSet>();
            SetTargets(_first, _second, _third);
            _set.Capture(LayoutOrientation.Landscape);

            _third.SetParent(_right, false);
            _second.SetSiblingIndex(0);
            _first.sizeDelta = new Vector2(30f, 40f);
            _set.Capture(LayoutOrientation.Portrait);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_root);
        }

        [Test]
        public void Apply_PortraitThenLandscape_RestoresOrderAndRect()
        {
            _set.Apply(LayoutOrientation.Portrait);
            _set.Apply(LayoutOrientation.Landscape);

            AssertLandscape();
        }

        [Test]
        public void Apply_Portrait_MovesBlocks()
        {
            _set.Apply(LayoutOrientation.Landscape);
            _set.Apply(LayoutOrientation.Portrait);

            AssertPortrait();
        }

        [Test]
        public void Apply_SameOrientationTwice_ChangesNothing()
        {
            _set.Apply(LayoutOrientation.Portrait);
            _set.Apply(LayoutOrientation.Portrait);

            AssertPortrait();
        }

        [Test]
        public void Apply_ManagedBlockBeforeStaticBlock_RestoresOrder()
        {
            _third.SetParent(_left, false);
            _third.SetSiblingIndex(0);

            _set.Apply(LayoutOrientation.Landscape);

            AssertLandscape();
        }

        [Test]
        public void Apply_InactiveObject_MovesBlocks()
        {
            _set.Apply(LayoutOrientation.Landscape);
            _root.SetActive(false);

            _set.Apply(LayoutOrientation.Portrait);

            AssertPortrait();
        }

        [Test]
        public void Apply_PortraitObjects_AreActiveOnlyInPortrait()
        {
            var container = CreateChild("Container", _root.transform);
            SetPortraitObjects(container.gameObject);

            _set.Apply(LayoutOrientation.Landscape);
            Assert.IsFalse(container.gameObject.activeSelf);

            _set.Apply(LayoutOrientation.Portrait);
            Assert.IsTrue(container.gameObject.activeSelf);
        }

        [Test]
        public void Apply_Landscape_DeactivatesPortraitObjectsAfterBlocksLeft()
        {
            var container = CreateChild("Container", _root.transform);
            SetPortraitObjects(container.gameObject);
            _third.SetParent(container, false);
            _set.Capture(LayoutOrientation.Portrait);
            _third.SetParent(_left, false);
            _set.Capture(LayoutOrientation.Landscape);
            _set.Apply(LayoutOrientation.Portrait);
            var scrollRect = _third.gameObject.AddComponent<ScrollRect>();
            scrollRect.velocity = Vector2.one;

            _set.Apply(LayoutOrientation.Landscape);

            Assert.AreEqual(Vector2.one, scrollRect.velocity);
            Assert.IsTrue(_third.gameObject.activeInHierarchy);
            Assert.AreEqual(_left, _third.parent);
            Assert.IsFalse(container.gameObject.activeSelf);
        }

        private void SetPortraitObjects(params GameObject[] objects)
        {
            var serializedObject = new SerializedObject(_set);
            var property = serializedObject.FindProperty("_portraitObjects");
            property.arraySize = objects.Length;

            for (var index = 0; index < objects.Length; index++)
            {
                property.GetArrayElementAtIndex(index).objectReferenceValue = objects[index];
            }

            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        private void AssertLandscape()
        {
            Assert.AreEqual(_left, _static.parent);
            Assert.AreEqual(0, _static.GetSiblingIndex());
            Assert.AreEqual(1, _first.GetSiblingIndex());
            Assert.AreEqual(2, _second.GetSiblingIndex());
            Assert.AreEqual(_left, _third.parent);
            Assert.AreEqual(3, _third.GetSiblingIndex());
            Assert.AreEqual(new Vector2(10f, 20f), _first.sizeDelta);
        }

        private void AssertPortrait()
        {
            Assert.AreEqual(0, _second.GetSiblingIndex());
            Assert.AreEqual(1, _static.GetSiblingIndex());
            Assert.AreEqual(2, _first.GetSiblingIndex());
            Assert.AreEqual(_right, _third.parent);
            Assert.AreEqual(new Vector2(30f, 40f), _first.sizeDelta);
        }

        private RectTransform CreateChild(string name, Transform parent)
        {
            var child = new GameObject(name, typeof(RectTransform));
            child.transform.SetParent(parent, false);

            return (RectTransform)child.transform;
        }

        private void SetTargets(params RectTransform[] targets)
        {
            var serializedObject = new SerializedObject(_set);
            var entries = serializedObject.FindProperty("_entries");
            entries.arraySize = targets.Length;

            for (var index = 0; index < targets.Length; index++)
            {
                entries.GetArrayElementAtIndex(index).FindPropertyRelative("_target").objectReferenceValue = targets[index];
            }

            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
