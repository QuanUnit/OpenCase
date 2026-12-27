using Shared.Tools.UI;
using Shared.UI.Layout;
using Shared.UI.Layout.Orientation;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Inventory.UI.Panels
{
    public class PickerPortraitScroll : MonoBehaviour, IOrientationRefreshable
    {
        [SerializeField] private ScrollRect _scrollRect;
        [SerializeField] private ScrollFocus _scrollFocus;
        [SerializeField] private SkinPicker _skinPicker;
        [SerializeField] private RectTransform _pickerToolbar;

        private void OnEnable()
        {
            ResetScroll();
            _scrollRect.onValueChanged.AddListener(ScrollChangeHandle);
        }

        public void ScrollToTop()
        {
            _scrollFocus.ScrollToTop();
        }

        public void ScrollToPicker()
        {
            _scrollFocus.ScrollTo((RectTransform)_skinPicker.transform);
        }

        public void RefreshLayout(LayoutOrientation orientation, bool isOrientationChanged)
        {
            if (isOrientationChanged == false)
            {
                return;
            }

            ResetScroll();
        }

        private void ResetScroll()
        {
            _scrollRect.StopMovement();
            _scrollRect.content.anchoredPosition = Vector2.zero;
        }

        private void ScrollChangeHandle(Vector2 position)
        {
            var viewport = _scrollRect.viewport;
            var minimum = viewport.InverseTransformPoint(_pickerToolbar.TransformPoint(_pickerToolbar.rect.min)).y;
            var maximum = viewport.InverseTransformPoint(_pickerToolbar.TransformPoint(_pickerToolbar.rect.max)).y;
            var isToolbarShown = RectOverlapMath.IsOverlapping(minimum, maximum, viewport.rect.yMin, viewport.rect.yMax);

            if (isToolbarShown == false)
            {
                _skinPicker.CloseDropdowns();
            }
        }

        private void OnDisable()
        {
            _scrollRect.onValueChanged.RemoveListener(ScrollChangeHandle);
        }
    }
}
