using System.Collections.Generic;
using System.Linq;
using Features.OthersDrop.UI.Panels;
using Features.OthersDrop.UI.Views;
using NUnit.Framework;
using Shared.UI.Layout.Orientation;
using UnityEditor;
using UnityEngine;

namespace Features.OthersDrop.Tests.EditMode
{
    public class OthersDropBarTests
    {
        private static readonly Vector2 LandscapeItemSize = new Vector2(208f, 112f);
        private static readonly Vector2 PortraitItemSize = new Vector2(170f, 108f);

        private GameObject _barObject;
        private GameObject _prefabObject;
        private OthersDropBar _bar;
        private Transform _landscapeViewport;
        private Transform _portraitViewport;

        [SetUp]
        public void SetUp()
        {
            _barObject = new GameObject("Bar", typeof(RectTransform));
            _barObject.SetActive(false);
            _bar = _barObject.AddComponent<OthersDropBar>();
            _prefabObject = new GameObject("Item", typeof(RectTransform));
            var prefab = _prefabObject.AddComponent<OthersDropItem>();

            _landscapeViewport = CreateChild("Landscape");
            _portraitViewport = CreateChild("Portrait");

            var serialized = new SerializedObject(_bar);
            serialized.FindProperty("_itemPrefab").objectReferenceValue = prefab;
            serialized.FindProperty("_landscapeViewport").objectReferenceValue = _landscapeViewport;
            serialized.FindProperty("_portraitViewport").objectReferenceValue = _portraitViewport;
            serialized.FindProperty("_landscapeStartPosition").objectReferenceValue = CreateChild("LandscapeStart");
            serialized.FindProperty("_portraitStartPosition").objectReferenceValue = CreateChild("PortraitStart");
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_barObject);
            Object.DestroyImmediate(_prefabObject);
        }

        [Test]
        public void AddItem_HiddenPortraitBar_PutsNewestFirst()
        {
            _bar.RefreshLayout(LayoutOrientation.Portrait, true);

            AddItems("first", "second", "third");

            Assert.That(GetNames(_portraitViewport), Is.EqualTo(new[] { "third", "second", "first" }));
            Assert.That(GetSizes(_portraitViewport), Is.All.EqualTo(PortraitItemSize));
        }

        [Test]
        public void RefreshLayout_OrientationChanged_MovesItemsKeepingDropOrder()
        {
            AddItems("first", "second", "third");

            Assert.That(GetNames(_landscapeViewport), Is.EqualTo(new[] { "first", "second", "third" }));

            _bar.RefreshLayout(LayoutOrientation.Portrait, true);

            Assert.That(_landscapeViewport.childCount, Is.Zero);
            Assert.That(GetNames(_portraitViewport), Is.EqualTo(new[] { "third", "second", "first" }));

            _bar.RefreshLayout(LayoutOrientation.Landscape, true);

            Assert.That(_portraitViewport.childCount, Is.Zero);
            Assert.That(GetNames(_landscapeViewport), Is.EqualTo(new[] { "first", "second", "third" }));
            Assert.That(GetSizes(_landscapeViewport), Is.All.EqualTo(LandscapeItemSize));
        }

        private void AddItems(params string[] names)
        {
            foreach (var name in names)
            {
                _bar.AddItem(null, (skin, item) => item.name = name);
            }
        }

        private Transform CreateChild(string name)
        {
            var child = new GameObject(name, typeof(RectTransform)).transform;
            child.SetParent(_barObject.transform);

            return child;
        }

        private IEnumerable<string> GetNames(Transform container)
        {
            return container.Cast<Transform>().Select(child => child.name);
        }

        private IEnumerable<Vector2> GetSizes(Transform container)
        {
            return container.Cast<RectTransform>().Select(child => child.sizeDelta);
        }
    }
}
