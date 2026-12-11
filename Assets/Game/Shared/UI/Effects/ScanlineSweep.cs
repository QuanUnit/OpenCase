using DG.Tweening;
using UnityEngine;

namespace Shared.UI.Effects
{
    [DisallowMultipleComponent]
    public class ScanlineSweep : MonoBehaviour
    {
        [SerializeField] private RectTransform _area;
        [SerializeField] private RectTransform _bar;
        [SerializeField] private float _duration = 2.6f;
        [SerializeField] private float _pause = 0f;
        [SerializeField] private float _startDelay = 0f;
        [SerializeField] private Ease _ease = Ease.InOutCubic;
        [SerializeField] private bool _playOnEnable = true;

        private Sequence _sequence;

        private void OnEnable()
        {
            if (_playOnEnable == true)
            {
                Play();
            }
        }

        private void OnDisable()
        {
            Stop();
        }

        public void Play()
        {
            _sequence?.Kill();
            Apply(0f);

            _sequence = DOTween.Sequence()
                .Append(DOVirtual.Float(0f, 1f, _duration, Apply).SetEase(_ease))
                .AppendInterval(_pause)
                .SetLoops(-1, LoopType.Restart)
                .SetDelay(_startDelay)
                .SetUpdate(true)
                .SetLink(gameObject);
        }

        public void Stop()
        {
            _sequence?.Kill();
            _sequence = null;
            Apply(1f);
        }

        private void Apply(float progress)
        {
            var travel = (_area.rect.height + _bar.rect.height) * 0.5f;
            var position = _bar.anchoredPosition;
            position.y = Mathf.LerpUnclamped(travel, -travel, progress);
            _bar.anchoredPosition = position;
        }
    }
}
