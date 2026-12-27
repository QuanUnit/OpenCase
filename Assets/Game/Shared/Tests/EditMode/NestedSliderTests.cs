using System.Reflection;
using NUnit.Framework;
using Shared.UI.Layout;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Shared.Tests.EditMode
{
    public class NestedSliderTests
    {
        private EventSystem _eventSystem;
        private GameObject _root;
        private ScrollRect _scroll;
        private NestedSlider _slider;
        private int _changesCount;

        [SetUp]
        public void SetUp()
        {
            _eventSystem = new GameObject("EventSystem").AddComponent<EventSystem>();
            _eventSystem.pixelDragThreshold = 10;
            InvokeLifecycle("OnEnable");

            _root = CreateRect("Scroll", null, new Vector2(100f, 100f)).gameObject;
            _scroll = _root.AddComponent<ScrollRect>();
            _scroll.content = CreateRect("Content", _root.transform, new Vector2(100f, 1000f));
            _scroll.horizontal = false;
            _scroll.movementType = ScrollRect.MovementType.Unrestricted;

            var slider = CreateRect("Slider", _scroll.content, new Vector2(100f, 20f));
            var handleArea = CreateRect("HandleArea", slider, new Vector2(100f, 20f));
            var handle = CreateRect("Handle", handleArea, new Vector2(10f, 0f));

            _slider = slider.gameObject.AddComponent<NestedSlider>();
            _slider.handleRect = handle;
            _changesCount = 0;
            _slider.onValueChanged.AddListener(ValueChangeHandle);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_slider.gameObject);
            Object.DestroyImmediate(_root);
            InvokeLifecycle("OnDisable");
            Object.DestroyImmediate(_eventSystem.gameObject);
        }

        [Test]
        public void Drag_Vertical_ScrollsParentAndKeepsValue()
        {
            var start = _scroll.content.anchoredPosition;
            var eventData = Press(0, new Vector2(25f, 0f));

            Drag(eventData, new Vector2(30f, 60f));
            Release(eventData);

            Assert.AreNotEqual(start.y, _scroll.content.anchoredPosition.y);
            Assert.AreEqual(0f, _slider.value);
            Assert.AreEqual(0, _changesCount);
        }

        [Test]
        public void Drag_Horizontal_MovesSliderAndKeepsParent()
        {
            var start = _scroll.content.anchoredPosition;
            var eventData = Press(0, Vector2.zero);

            Drag(eventData, new Vector2(30f, 5f));
            Release(eventData);

            Assert.AreEqual(start, _scroll.content.anchoredPosition);
            Assert.AreEqual(0.8f, _slider.value, 0.001f);
        }

        [Test]
        public void Tap_WithParent_SetsValueOnRelease()
        {
            var eventData = Press(0, new Vector2(25f, 0f));

            Release(eventData);

            Assert.AreEqual(0.75f, _slider.value, 0.001f);
        }

        [Test]
        public void Press_WithoutRelease_KeepsValue()
        {
            var eventData = Press(0, new Vector2(25f, 0f));

            Assert.AreEqual(0f, _slider.value);
            Assert.IsTrue(eventData.useDragThreshold);
        }

        [Test]
        public void Press_WithoutParent_SetsValueAtOnce()
        {
            _slider.transform.SetParent(null, false);
            _slider.transform.position = Vector3.zero;

            var eventData = Press(0, new Vector2(25f, 0f));

            Assert.AreEqual(0.75f, _slider.value, 0.001f);
            Assert.IsFalse(eventData.useDragThreshold);

            Drag(eventData, new Vector2(25f, 60f));
            Drag(eventData, new Vector2(-25f, 60f));

            Assert.AreEqual(0.25f, _slider.value, 0.001f);
        }

        [Test]
        public void Gesture_NonInteractable_KeepsValueAndScrollsParent()
        {
            _slider.interactable = false;
            var start = _scroll.content.anchoredPosition;

            Release(Press(0, new Vector2(25f, 0f)));

            var eventData = Press(0, new Vector2(25f, 0f));
            Drag(eventData, new Vector2(25f, 60f));
            Release(eventData);

            Assert.AreEqual(0, _changesCount);
            Assert.AreNotEqual(start.y, _scroll.content.anchoredPosition.y);
        }

        [Test]
        public void SecondPointer_DuringScroll_DoesNotSwitchMode()
        {
            var first = Press(0, Vector2.zero);
            Drag(first, new Vector2(0f, 40f));

            var second = Press(1, new Vector2(25f, 0f));
            Drag(second, new Vector2(40f, 0f));
            Release(second);

            var start = _scroll.content.anchoredPosition;
            first.position = new Vector2(0f, 80f);
            _slider.OnDrag(first);

            Assert.AreNotEqual(start.y, _scroll.content.anchoredPosition.y);
            Assert.AreEqual(0, _changesCount);
        }

        [Test]
        public void Disable_DuringScroll_EndsParentDragAndNextGestureWorks()
        {
            var first = Press(0, Vector2.zero);
            Drag(first, new Vector2(0f, 40f));

            _slider.enabled = false;
            var start = _scroll.content.anchoredPosition;
            first.position = new Vector2(0f, 80f);
            _scroll.OnDrag(first);

            Assert.AreEqual(start, _scroll.content.anchoredPosition);

            _slider.enabled = true;
            _slider.OnDrag(first);

            Assert.AreEqual(0, _changesCount);

            Release(Press(1, new Vector2(25f, 0f)));

            Assert.AreEqual(1, _changesCount);
        }

        [Test]
        public void Block_DuringGesture_KeepsValueAndNextGestureWorks()
        {
            var tap = Press(0, new Vector2(25f, 0f));
            _slider.interactable = false;
            Release(tap);

            Assert.AreEqual(0f, _slider.value);

            _slider.interactable = true;
            var horizontal = Press(0, Vector2.zero);
            Drag(horizontal, new Vector2(30f, 5f));
            _slider.interactable = false;
            Drag(horizontal, new Vector2(-30f, 5f));
            Release(horizontal);

            Assert.AreEqual(0.8f, _slider.value, 0.001f);

            _slider.interactable = true;
            var vertical = Press(0, Vector2.zero);
            Drag(vertical, new Vector2(0f, 40f));
            _slider.interactable = false;
            Drag(vertical, new Vector2(0f, 80f));
            Release(vertical);

            Assert.AreEqual(0.8f, _slider.value, 0.001f);

            _slider.interactable = true;
            Release(Press(0, new Vector2(-25f, 0f)));

            Assert.AreEqual(0.25f, _slider.value, 0.001f);
        }

        [Test]
        public void Flick_VerticalWithoutBeginDrag_KeepsValue()
        {
            var eventData = Press(0, new Vector2(25f, 0f));
            eventData.position = new Vector2(30f, 60f);

            Release(eventData);

            Assert.AreEqual(0f, _slider.value);
            Assert.AreEqual(0, _changesCount);
        }

        [Test]
        public void Flick_HorizontalFromHandleWithoutBeginDrag_SetsValueAtReleasePosition()
        {
            var eventData = Press(0, new Vector2(-50f, 0f));
            eventData.position = new Vector2(30f, 5f);

            Release(eventData);

            Assert.AreEqual(0.8f, _slider.value, 0.001f);
        }

        [Test]
        public void Tap_JitterInsideThreshold_SetsValue()
        {
            var eventData = Press(0, new Vector2(25f, 0f));
            eventData.position = new Vector2(28f, 8f);

            Release(eventData);

            Assert.AreEqual(0.78f, _slider.value, 0.001f);
        }

        [Test]
        public void Tap_MovementInsideRaisedThreshold_SetsValue()
        {
            _eventSystem.pixelDragThreshold = 100;
            var eventData = Press(0, new Vector2(25f, 0f));
            eventData.position = new Vector2(28f, 60f);

            Release(eventData);

            Assert.AreEqual(0.78f, _slider.value, 0.001f);
        }

        private PointerEventData Press(int pointerId, Vector2 position)
        {
            var eventData = new PointerEventData(null)
            {
                pointerId = pointerId,
                button = PointerEventData.InputButton.Left,
                position = position,
                pressPosition = position,
                pointerPressRaycast = new RaycastResult { screenPosition = position },
                useDragThreshold = true,
            };

            _slider.OnPointerDown(eventData);
            _slider.OnInitializePotentialDrag(eventData);

            return eventData;
        }

        private void Drag(PointerEventData eventData, Vector2 position)
        {
            if (eventData.dragging == false)
            {
                eventData.position = (eventData.pressPosition + position) * 0.5f;
                Execute(ExecuteEvents.beginDragHandler, eventData);
                eventData.dragging = true;
            }

            eventData.position = position;
            _slider.OnDrag(eventData);
        }

        private void Release(PointerEventData eventData)
        {
            _slider.OnPointerUp(eventData);

            if (eventData.dragging == true)
            {
                Execute(ExecuteEvents.endDragHandler, eventData);
                eventData.dragging = false;
            }
        }

        private void Execute<THandler>(ExecuteEvents.EventFunction<THandler> function, PointerEventData eventData)
            where THandler : IEventSystemHandler
        {
            if (_slider is THandler handler)
            {
                function.Invoke(handler, eventData);
            }
        }

        private void InvokeLifecycle(string methodName)
        {
            var method = typeof(EventSystem).GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic);
            method.Invoke(_eventSystem, null);
        }

        private void ValueChangeHandle(float value)
        {
            _changesCount++;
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
