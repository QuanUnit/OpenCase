using System.Reflection;
using NUnit.Framework;
using Shared.UI.Layout;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Shared.Tests.EditMode
{
    public class NestedScrollRectTests
    {
        private GameObject _root;
        private ScrollRect _outer;
        private NestedScrollRect _inner;

        [SetUp]
        public void SetUp()
        {
            _root = CreateRect("Outer", null, new Vector2(100f, 100f)).gameObject;
            _outer = _root.AddComponent<ScrollRect>();
            _outer.content = CreateRect("Content", _root.transform, new Vector2(100f, 1000f));
            _outer.horizontal = false;
            _outer.movementType = ScrollRect.MovementType.Unrestricted;

            var inner = CreateRect("Inner", _outer.content, new Vector2(100f, 100f));
            _inner = inner.gameObject.AddComponent<NestedScrollRect>();
            _inner.content = CreateRect("InnerContent", inner, new Vector2(1000f, 100f));
            _inner.vertical = false;
            _inner.movementType = ScrollRect.MovementType.Unrestricted;
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_root);
        }

        [Test]
        public void Drag_AcrossOwnAxis_MovesParentOnly()
        {
            var outerStart = _outer.content.anchoredPosition;
            var innerStart = _inner.content.anchoredPosition;

            Drag(new Vector2(5f, 40f));

            Assert.AreNotEqual(outerStart.y, _outer.content.anchoredPosition.y);
            Assert.AreEqual(innerStart, _inner.content.anchoredPosition);
        }

        [Test]
        public void Drag_AlongOwnAxis_MovesSelfOnly()
        {
            var outerStart = _outer.content.anchoredPosition;
            var innerStart = _inner.content.anchoredPosition;

            Drag(new Vector2(-40f, 5f));

            Assert.AreEqual(outerStart, _outer.content.anchoredPosition);
            Assert.AreNotEqual(innerStart.x, _inner.content.anchoredPosition.x);
        }

        [Test]
        public void Scroll_AcrossOwnAxis_MovesParentOnly()
        {
            var outerStart = _outer.content.anchoredPosition;
            var innerStart = _inner.content.anchoredPosition;

            _inner.OnScroll(new PointerEventData(null) { scrollDelta = new Vector2(0f, -3f) });

            Assert.AreNotEqual(outerStart.y, _outer.content.anchoredPosition.y);
            Assert.AreEqual(innerStart, _inner.content.anchoredPosition);
        }

        [Test]
        public void Drag_SecondFingerDuringForwardedDrag_ParentStillEnds()
        {
            var first = Begin(0, new Vector2(5f, 40f));
            var second = Begin(1, new Vector2(-40f, 5f));

            _inner.OnEndDrag(first);
            _inner.OnEndDrag(second);

            Assert.IsFalse(IsDragging(_outer));
        }

        [Test]
        public void Drag_SecondFingerDuringForwardedDrag_IsIgnored()
        {
            Begin(0, new Vector2(5f, 40f));
            var innerStart = _inner.content.anchoredPosition;

            var second = Begin(1, new Vector2(-40f, 5f));
            second.position *= 2f;
            _inner.OnDrag(second);

            Assert.AreEqual(innerStart, _inner.content.anchoredPosition);
        }

        [Test]
        public void Disable_DuringForwardedDrag_EndsParentDrag()
        {
            Begin(0, new Vector2(5f, 40f));

            _inner.enabled = false;

            Assert.IsFalse(IsDragging(_outer));
        }

        private PointerEventData Begin(int pointerId, Vector2 delta)
        {
            var eventData = new PointerEventData(null)
            {
                button = PointerEventData.InputButton.Left,
                pointerId = pointerId,
                pressPosition = Vector2.zero,
                position = Vector2.zero,
            };

            _inner.OnInitializePotentialDrag(eventData);
            eventData.position = delta;
            _inner.OnBeginDrag(eventData);

            return eventData;
        }

        private bool IsDragging(ScrollRect scroll)
        {
            return (bool)typeof(ScrollRect)
                .GetField("m_Dragging", BindingFlags.Instance | BindingFlags.NonPublic)
                .GetValue(scroll);
        }

        private void Drag(Vector2 delta)
        {
            var eventData = new PointerEventData(null)
            {
                button = PointerEventData.InputButton.Left,
                pressPosition = Vector2.zero,
                position = Vector2.zero,
            };

            _inner.OnInitializePotentialDrag(eventData);
            eventData.position = delta * 0.5f;
            _inner.OnBeginDrag(eventData);
            eventData.position = delta;
            _inner.OnDrag(eventData);
            _inner.OnEndDrag(eventData);
        }

        private RectTransform CreateRect(string name, Transform parent, Vector2 size)
        {
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.SetParent(parent, false);
            rect.sizeDelta = size;

            return rect;
        }
    }
}
