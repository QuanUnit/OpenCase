using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Shared.UI.Layout
{
    public class NestedSlider : Slider, IBeginDragHandler, IEndDragHandler
    {
        private enum Gesture
        {
            None,
            Pending,
            Sliding,
            Scrolling
        }

        private ScrollRect _parentScroll;
        private PointerEventData _eventData;
        private Gesture _gesture;

        public override void OnPointerDown(PointerEventData eventData)
        {
            if (IsOtherPointer(eventData) == true)
            {
                return;
            }

            _parentScroll = FindVerticalScroll();

            if (_parentScroll == null)
            {
                _gesture = Gesture.None;
                base.OnPointerDown(eventData);
                return;
            }

            if (eventData.button != PointerEventData.InputButton.Left)
            {
                return;
            }

            _eventData = eventData;
            _gesture = Gesture.Pending;
        }

        public override void OnInitializePotentialDrag(PointerEventData eventData)
        {
            var parentScroll = FindVerticalScroll();

            if (parentScroll == null)
            {
                base.OnInitializePotentialDrag(eventData);
                return;
            }

            eventData.useDragThreshold = true;
            parentScroll.OnInitializePotentialDrag(eventData);
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (_gesture != Gesture.Pending || IsOtherPointer(eventData) == true)
            {
                return;
            }

            if (ScrollGestures.IsVertical(eventData.position - eventData.pressPosition) == true)
            {
                _gesture = Gesture.Scrolling;
                _parentScroll.OnBeginDrag(eventData);
                return;
            }

            _gesture = Gesture.Sliding;
            base.OnPointerDown(eventData);
        }

        public override void OnDrag(PointerEventData eventData)
        {
            if (IsOtherPointer(eventData) == true)
            {
                return;
            }

            if (_gesture == Gesture.Scrolling)
            {
                _parentScroll.OnDrag(eventData);
                return;
            }

            if (_gesture == Gesture.Sliding || FindVerticalScroll() == null)
            {
                base.OnDrag(eventData);
            }
        }

        public override void OnPointerUp(PointerEventData eventData)
        {
            if (IsOtherPointer(eventData) == true)
            {
                return;
            }

            if (_gesture == Gesture.Pending)
            {
                _gesture = Gesture.None;

                if (FindVerticalScroll() == _parentScroll)
                {
                    ApplyReleaseWithoutDrag(eventData);
                }
            }

            base.OnPointerUp(eventData);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (IsOtherPointer(eventData) == true)
            {
                return;
            }

            EndGesture();
        }

        protected override void OnDisable()
        {
            EndGesture();
            base.OnDisable();
        }

        private void ApplyReleaseWithoutDrag(PointerEventData eventData)
        {
            var delta = eventData.position - eventData.pressPosition;
            var threshold = EventSystem.current.pixelDragThreshold;
            var isDragDistance = delta.sqrMagnitude >= threshold * threshold;

            if (isDragDistance == true && ScrollGestures.IsVertical(delta) == true)
            {
                return;
            }

            base.OnPointerDown(eventData);

            if (isDragDistance == true)
            {
                base.OnDrag(eventData);
            }
        }

        private void EndGesture()
        {
            var isScrolling = _gesture == Gesture.Scrolling;
            _gesture = Gesture.None;

            if (isScrolling == true)
            {
                _parentScroll.OnEndDrag(_eventData);
            }
        }

        private bool IsOtherPointer(PointerEventData eventData)
        {
            return _gesture != Gesture.None && eventData.pointerId != _eventData.pointerId;
        }

        private ScrollRect FindVerticalScroll()
        {
            var parentScroll = ScrollGestures.FindParentScroll(transform);

            if (parentScroll == null || parentScroll.vertical == false)
            {
                return null;
            }

            return parentScroll;
        }
    }
}
