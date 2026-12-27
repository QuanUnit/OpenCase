using Features.Inventory.UI.Panels;
using NUnit.Framework;
using Shared.UI.Layout.Orientation;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Inventory.Tests.EditMode
{
    public class PickerPortraitScrollTests
    {
        private GameObject _root;
        private ScrollRect _scroll;
        private PickerPortraitScroll _pickerScroll;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Root", typeof(RectTransform));

            var viewport = new GameObject("Scroll", typeof(RectTransform));
            viewport.transform.SetParent(_root.transform, false);
            _scroll = viewport.AddComponent<ScrollRect>();

            var content = new GameObject("Content", typeof(RectTransform));
            content.transform.SetParent(viewport.transform, false);
            _scroll.content = (RectTransform)content.transform;

            _pickerScroll = _root.AddComponent<PickerPortraitScroll>();

            var serialized = new SerializedObject(_pickerScroll);
            serialized.FindProperty("_scrollRect").objectReferenceValue = _scroll;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_root);
        }

        [Test]
        public void RefreshLayout_OrientationChanged_ResetsScroll()
        {
            _scroll.content.anchoredPosition = new Vector2(0f, 300f);

            _pickerScroll.RefreshLayout(LayoutOrientation.Portrait, true);

            Assert.AreEqual(Vector2.zero, _scroll.content.anchoredPosition);
        }

        [Test]
        public void RefreshLayout_SizeOnly_KeepsScroll()
        {
            _scroll.content.anchoredPosition = new Vector2(0f, 300f);

            _pickerScroll.RefreshLayout(LayoutOrientation.Portrait, false);

            Assert.AreEqual(new Vector2(0f, 300f), _scroll.content.anchoredPosition);
        }
    }
}
