using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Shared.UI.Layout
{
    public class NestedScrollRect : ScrollRect
    {
        private ScrollRect _parentScroll;
        private PointerEventData _forwardedEventData;

        public override void OnInitializePotentialDrag(PointerEventData eventData)
        {
            if (IsOtherPointer(eventData) == true)
            {
                return;
            }

            _parentScroll = ScrollGestures.FindParentScroll(transform);

            if (_parentScroll != null)
            {
                _parentScroll.OnInitializePotentialDrag(eventData);
            }

            base.OnInitializePotentialDrag(eventData);
        }

        public override void OnBeginDrag(PointerEventData eventData)
        {
            if (IsOtherPointer(eventData) == true)
            {
                return;
            }

            var isForwarding = _parentScroll != null && IsAcross(eventData.position - eventData.pressPosition) == true;

            if (isForwarding == true)
            {
                _forwardedEventData = eventData;
                _parentScroll.OnBeginDrag(eventData);
                return;
            }

            base.OnBeginDrag(eventData);
        }

        public override void OnDrag(PointerEventData eventData)
        {
            if (IsOtherPointer(eventData) == true)
            {
                return;
            }

            if (_forwardedEventData != null)
            {
                _parentScroll.OnDrag(eventData);
                return;
            }

            base.OnDrag(eventData);
        }

        public override void OnEndDrag(PointerEventData eventData)
        {
            if (IsOtherPointer(eventData) == true)
            {
                return;
            }

            if (_forwardedEventData != null)
            {
                EndForwardedDrag();
                return;
            }

            base.OnEndDrag(eventData);
        }

        public override void OnScroll(PointerEventData eventData)
        {
            var parentScroll = ScrollGestures.FindParentScroll(transform);

            if (parentScroll != null && IsAcross(eventData.scrollDelta) == true)
            {
                parentScroll.OnScroll(eventData);
                return;
            }

            base.OnScroll(eventData);
        }

        protected override void OnDisable()
        {
            EndForwardedDrag();
            base.OnDisable();
        }

        private void EndForwardedDrag()
        {
            if (_forwardedEventData == null)
            {
                return;
            }

            var eventData = _forwardedEventData;
            _forwardedEventData = null;
            _parentScroll.OnEndDrag(eventData);
        }

        private bool IsOtherPointer(PointerEventData eventData)
        {
            return _forwardedEventData != null && eventData.pointerId != _forwardedEventData.pointerId;
        }

        private bool IsAcross(Vector2 delta)
        {
            var isVerticalDelta = ScrollGestures.IsVertical(delta);

            return isVerticalDelta == true ? vertical == false : horizontal == false;
        }
    }
}
