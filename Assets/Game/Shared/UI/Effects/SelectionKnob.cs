using DG.Tweening;
using Shared.UI.Layout.Orientation;
using Shared.UI.Theme;
using UnityEngine;
using UnityEngine.UI;

namespace Shared.UI.Effects
{
    [DisallowMultipleComponent]
    public class SelectionKnob : MonoBehaviour, IOrientationRefreshable
    {
        [SerializeField] private RectTransform _knob;
        [SerializeField] private RectTransform _container;
        [SerializeField] private UiTheme _theme;
        [SerializeField] private Ease _ease = Ease.OutCubic;
        [SerializeField] private bool _isMatchingOptionSize;

        private RectTransform _selected;
        private Tween _tween;
        private bool _isPlaced;

        private void OnDisable()
        {
            _tween?.Kill();
            _tween = null;
            _isPlaced = false;
        }

        private void LateUpdate()
        {
            if (_isPlaced == true || _selected == null)
            {
                return;
            }

            ApplyPosition(GetTargetX());
            _isPlaced = true;
        }

        public void Select(RectTransform option)
        {
            _selected = option;
            _knob.gameObject.SetActive(_selected != null);

            if (_selected == null || _isPlaced == false)
            {
                return;
            }

            _tween?.Kill();
            _tween = DOVirtual.Float(_knob.anchoredPosition.x, GetTargetX(), _theme.BaseDuration, ApplyPosition)
                .SetEase(_ease)
                .SetUpdate(true)
                .SetLink(gameObject);
        }

        public void RefreshLayout(LayoutOrientation orientation, bool isOrientationChanged)
        {
            if (_selected == null)
            {
                return;
            }

            _tween?.Kill();
            _tween = null;
            ApplyPosition(GetTargetX());
            _isPlaced = true;
        }

        private float GetTargetX()
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(_container);
            MatchOptionSize();

            var center = _container.InverseTransformPoint(_selected.TransformPoint(_selected.rect.center));

            return center.x - _container.rect.center.x;
        }

        private void MatchOptionSize()
        {
            if (_isMatchingOptionSize == false)
            {
                return;
            }

            _knob.sizeDelta = _selected.rect.size;
        }

        private void ApplyPosition(float positionX)
        {
            _knob.anchoredPosition = new Vector2(positionX, _knob.anchoredPosition.y);
        }
    }
}
