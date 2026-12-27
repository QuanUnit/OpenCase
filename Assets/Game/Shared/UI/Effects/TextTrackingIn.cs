using DG.Tweening;
using Shared.Tools.UI;
using TMPro;
using UnityEngine;

namespace Shared.UI.Effects
{
    [DisallowMultipleComponent]
    public class TextTrackingIn : MonoBehaviour
    {
        [SerializeField] private TMP_Text _text;
        [SerializeField] private float _fromSpacing = 40f;
        [SerializeField] private float _toSpacing = 4f;
        [SerializeField] private float _duration = 0.5f;
        [SerializeField] private Ease _ease = Ease.OutCubic;
        [SerializeField, Min(1f)] private float _minFontSize = 40f;
        [SerializeField, Min(1f)] private float _maxFontSize = 64f;

        private Tween _tween;
        private float _startSpacing;
        private float _progress;

        private void OnDisable()
        {
            Stop();
        }

        public void Hide()
        {
            Stop();
            _progress = 0f;
            Refit();
        }

        public Tween Play(float delay)
        {
            Hide();

            _tween = DOVirtual
                .Float(0f, 1f, _duration, Apply)
                .SetDelay(delay)
                .SetEase(_ease)
                .SetUpdate(true)
                .SetLink(gameObject);

            return _tween;
        }

        public void Refit()
        {
            var availableWidth = _text.rectTransform.rect.width;
            var widthAtMaxSize = GetWidth(_maxFontSize, _toSpacing);
            var fontSize = TextTrackingMath.GetFontSize(_minFontSize, _maxFontSize, widthAtMaxSize, availableWidth);
            var widthAtFrom = GetWidth(fontSize, _fromSpacing);
            var widthAtTo = GetWidth(fontSize, _toSpacing);

            _startSpacing = TextTrackingMath.GetStartSpacing(_fromSpacing, _toSpacing, widthAtFrom, widthAtTo, availableWidth);

            Apply(_progress);
        }

        public void Stop()
        {
            _tween?.Kill();
            _tween = null;
        }

        private float GetWidth(float fontSize, float spacing)
        {
            _text.fontSize = fontSize;
            _text.characterSpacing = spacing;

            return _text.GetPreferredValues(_text.text).x;
        }

        private void Apply(float progress)
        {
            _progress = progress;
            _text.characterSpacing = Mathf.LerpUnclamped(_startSpacing, _toSpacing, progress);
            _text.alpha = Mathf.Clamp01(progress);
        }
    }
}
