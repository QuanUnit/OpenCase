using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Shared.UI.Effects
{
    [DisallowMultipleComponent]
    public class ShockwaveRing : MonoBehaviour
    {
        [SerializeField] private Graphic _ring;
        [SerializeField] private float _startScale = 0.4f;
        [SerializeField] private float _endScale = 2.6f;
        [SerializeField, Range(0f, 1f)] private float _startAlpha = 0.8f;
        [SerializeField] private float _duration = 1.1f;
        [SerializeField] private Ease _scaleEase = Ease.OutCubic;
        [SerializeField] private Ease _fadeEase = Ease.OutQuad;

        private Sequence _sequence;

        private void OnEnable()
        {
            Apply(_endScale, 0f);
        }

        private void OnDisable()
        {
            Stop();
        }

        public void Play()
        {
            Play(_endScale, _duration);
        }

        public void Play(float endScale, float duration)
        {
            _sequence?.Kill();
            Apply(_startScale, _startAlpha);

            _sequence = DOTween.Sequence()
                .Join(DOVirtual.Float(_startScale, endScale, duration, value => ApplyScale(value)).SetEase(_scaleEase))
                .Join(DOVirtual.Float(_startAlpha, 0f, duration, value => ApplyAlpha(value)).SetEase(_fadeEase))
                .SetUpdate(true)
                .SetLink(gameObject);
        }

        public void Stop()
        {
            _sequence?.Kill();
            _sequence = null;
            Apply(_endScale, 0f);
        }

        private void Apply(float scale, float alpha)
        {
            ApplyScale(scale);
            ApplyAlpha(alpha);
        }

        private void ApplyScale(float scale)
        {
            _ring.rectTransform.localScale = new Vector3(scale, scale, 1f);
        }

        private void ApplyAlpha(float alpha)
        {
            var color = _ring.color;
            color.a = alpha;
            _ring.color = color;
        }
    }
}
