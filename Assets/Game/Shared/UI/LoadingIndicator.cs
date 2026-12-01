using DG.Tweening;
using Shared.ContentLoading;
using Shared.UI.Theme;
using UnityEngine;
using UnityEngine.UI;

namespace Shared.UI
{
    [DisallowMultipleComponent]
    public class LoadingIndicator : MonoBehaviour
    {
        private const float FullTurnDegrees = 360f;

        [SerializeField] private ContentLoadingConfig _config;
        [SerializeField] private UiTheme _theme;
        [SerializeField] private UiColorToken _colorToken = UiColorToken.Accent;
        [SerializeField] private Image _ring;

        private Tween _delayTween;
        private Tween _rotationTween;

        private void OnDisable()
        {
            KillTweens();
        }

        public void Show()
        {
            if (_delayTween != null || _rotationTween != null)
            {
                return;
            }

            _delayTween = DOVirtual
                .DelayedCall(_config.ShowDelay, Appear)
                .SetUpdate(true)
                .SetLink(gameObject);
        }

        public void Hide()
        {
            KillTweens();

            _ring.enabled = false;
        }

        private void KillTweens()
        {
            _delayTween?.Kill();
            _delayTween = null;
            _rotationTween?.Kill();
            _rotationTween = null;
        }

        private void Appear()
        {
            _delayTween = null;

            var halfRatio = _config.SizeRatio * 0.5f;
            var rectTransform = _ring.rectTransform;
            rectTransform.anchorMin = new Vector2(0.5f - halfRatio, 0.5f - halfRatio);
            rectTransform.anchorMax = new Vector2(0.5f + halfRatio, 0.5f + halfRatio);
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;
            rectTransform.localRotation = Quaternion.identity;

            _ring.color = _theme.GetColor(_colorToken);
            _ring.enabled = true;

            _rotationTween = rectTransform
                .DOLocalRotate(new Vector3(0f, 0f, -FullTurnDegrees), FullTurnDegrees / _config.RotationSpeed, RotateMode.FastBeyond360)
                .SetEase(Ease.Linear)
                .SetLoops(-1, LoopType.Restart)
                .SetUpdate(true)
                .SetLink(gameObject);
        }
    }
}
