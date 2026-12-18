using DG.Tweening;
using Shared.UI.Theme;
using UnityEngine;
using UnityEngine.UI;

namespace Shared.UI.Effects
{
    [DisallowMultipleComponent]
    public class SelectionKnob : MonoBehaviour
    {
        [SerializeField] private RectTransform _knob;
        [SerializeField] private RectTransform _container;
        [SerializeField] private UiTheme _theme;
        [SerializeField] private Ease _ease = Ease.OutCubic;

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

        private float GetTargetX()
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(_container);

            var center = _container.InverseTransformPoint(_selected.TransformPoint(_selected.rect.center));

            return center.x - _container.rect.center.x;
        }

        private void ApplyPosition(float positionX)
        {
            _knob.anchoredPosition = new Vector2(positionX, _knob.anchoredPosition.y);
        }
    }
}
