using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Shared.UI.Layout
{
    [DisallowMultipleComponent]
    public class ScrollFocus : MonoBehaviour
    {
        [SerializeField] private ScrollRect _scrollRect;
        [SerializeField, Min(0f)] private float _duration = 0.3f;
        [SerializeField, Min(0f)] private float _margin;
        [SerializeField] private Ease _ease = Ease.OutCubic;

        private Tween _tween;

        private void OnDisable()
        {
            _tween?.Kill();
            _tween = null;
        }

        public void ScrollTo(RectTransform target)
        {
            if (_scrollRect.isActiveAndEnabled == false)
            {
                return;
            }

            Canvas.ForceUpdateCanvases();

            var content = _scrollRect.content;
            var targetTop = content.InverseTransformPoint(target.TransformPoint(new Vector3(0f, target.rect.yMax))).y;

            MoveTo(content.rect.yMax - targetTop - _margin);
        }

        public void ScrollToTop()
        {
            if (_scrollRect.isActiveAndEnabled == false)
            {
                return;
            }

            Canvas.ForceUpdateCanvases();

            MoveTo(0f);
        }

        private void MoveTo(float top)
        {
            var viewport = _scrollRect.viewport == null ? (RectTransform)_scrollRect.transform : _scrollRect.viewport;
            var hiddenHeight = _scrollRect.content.rect.height - viewport.rect.height;

            _tween?.Kill();
            _scrollRect.StopMovement();

            if (hiddenHeight <= 0f)
            {
                return;
            }

            var position = 1f - Mathf.Clamp01(top / hiddenHeight);

            _tween = DOVirtual
                .Float(_scrollRect.verticalNormalizedPosition, position, _duration, ApplyPosition)
                .SetEase(_ease)
                .SetUpdate(true)
                .SetLink(gameObject);
        }

        private void ApplyPosition(float position)
        {
            if (_scrollRect.isActiveAndEnabled == false)
            {
                _tween?.Kill();
                _tween = null;

                return;
            }

            _scrollRect.verticalNormalizedPosition = position;
        }
    }
}
