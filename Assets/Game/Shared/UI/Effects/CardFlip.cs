using DG.Tweening;
using UnityEngine;

namespace Shared.UI.Effects
{
    [DisallowMultipleComponent]
    public class CardFlip : MonoBehaviour
    {
        [SerializeField] private Transform _target;
        [SerializeField] private float _startAngle = 90f;
        [SerializeField] private float _startScale = 0.6f;
        [SerializeField] private float _overshootScale = 1.04f;
        [SerializeField, Range(0f, 1f)] private float _overshootShare = 0.7f;
        [SerializeField] private float _duration = 0.6f;
        [SerializeField] private Ease _rotationEase = Ease.OutCubic;
        [SerializeField] private Ease _scaleEase = Ease.OutQuad;
        [SerializeField] private Ease _settleEase = Ease.OutBack;
        [SerializeField] private bool _hideOnEnable = true;

        private Sequence _sequence;

        private void OnEnable()
        {
            if (_hideOnEnable == true)
            {
                ApplyRotation(_startAngle);
                ApplyScale(_startScale);
            }
        }

        private void OnDisable()
        {
            Complete();
        }

        public Tween Play(float delay)
        {
            _sequence?.Kill();
            ApplyRotation(_startAngle);
            ApplyScale(_startScale);

            var riseDuration = _duration * _overshootShare;
            var settleDuration = _duration - riseDuration;

            var scaleSequence = DOTween.Sequence()
                .Append(DOVirtual.Float(_startScale, _overshootScale, riseDuration, ApplyScale).SetEase(_scaleEase))
                .Append(DOVirtual.Float(_overshootScale, 1f, settleDuration, ApplyScale).SetEase(_settleEase));

            _sequence = DOTween.Sequence()
                .Join(DOVirtual.Float(_startAngle, 0f, _duration, ApplyRotation).SetEase(_rotationEase))
                .Join(scaleSequence)
                .SetDelay(delay)
                .SetUpdate(true)
                .SetLink(gameObject)
                .OnKill(Restore);

            return _sequence;
        }

        public void Complete()
        {
            _sequence?.Kill();
            _sequence = null;
            Restore();
        }

        private void Restore()
        {
            ApplyRotation(0f);
            ApplyScale(1f);
        }

        private void ApplyRotation(float angle)
        {
            _target.localRotation = Quaternion.Euler(0f, angle, 0f);
        }

        private void ApplyScale(float scale)
        {
            _target.localScale = new Vector3(scale, scale, 1f);
        }

#if UNITY_EDITOR

        private void Reset()
        {
            _target = transform;
        }

#endif
    }
}
