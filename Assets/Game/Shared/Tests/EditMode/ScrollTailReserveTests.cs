using NUnit.Framework;
using Shared.UI.Layout;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Shared.Tests.EditMode
{
    public class ScrollTailReserveTests
    {
        private GameObject _viewport;
        private LayoutElement _tail;
        private ScrollTailReserve _reserve;

        [SetUp]
        public void SetUp()
        {
            _viewport = new GameObject("Viewport", typeof(RectTransform));
            ((RectTransform)_viewport.transform).sizeDelta = new Vector2(600f, 1200f);

            var content = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup));
            content.transform.SetParent(_viewport.transform, false);
            var group = content.GetComponent<VerticalLayoutGroup>();
            group.spacing = 24f;
            group.padding = new RectOffset(0, 0, 0, 26);

            var anchor = new GameObject("Anchor", typeof(RectTransform), typeof(LayoutElement));
            anchor.transform.SetParent(content.transform, false);
            anchor.GetComponent<LayoutElement>().preferredHeight = 1000f;

            var tail = new GameObject("Tail", typeof(RectTransform), typeof(LayoutElement));
            tail.transform.SetParent(content.transform, false);
            _tail = tail.GetComponent<LayoutElement>();

            _reserve = _viewport.AddComponent<ScrollTailReserve>();

            var serializedReserve = new SerializedObject(_reserve);
            serializedReserve.FindProperty("_tail").objectReferenceValue = _tail;
            serializedReserve.FindProperty("_anchor").objectReferenceValue = anchor.transform;
            serializedReserve.FindProperty("_content").objectReferenceValue = group;
            serializedReserve.ApplyModifiedPropertiesWithoutUndo();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_viewport);
        }

        [Test]
        public void Refresh_TallViewport_ReservesRestOfViewportBelowAnchor()
        {
            _reserve.Refresh();

            Assert.AreEqual(150f, _tail.minHeight);
        }

        [Test]
        public void Refresh_ShortViewport_ReservesNothing()
        {
            ((RectTransform)_viewport.transform).sizeDelta = new Vector2(600f, 800f);

            _reserve.Refresh();

            Assert.AreEqual(0f, _tail.minHeight);
        }
    }
}
