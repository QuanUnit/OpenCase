using DG.Tweening;
using UnityEngine;

namespace Shared.UI.Effects
{
    [DisallowMultipleComponent]
    public class RotateLoop : MonoBehaviour
    {
        [SerializeField] private Transform _target;
        [SerializeField] private float _degreesPerSecond = -12f;
        [SerializeField] private bool _playOnEnable = true;

        private Tween _tween;
        private Quaternion _restRotation;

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
            if (_tween == null)
            {
                _restRotation = _target.localRotation;
            }

            _tween?.Kill();

            if (Mathf.Approximately(_degreesPerSecond, 0f) == true)
            {
                _tween = null;

                return;
            }

            var direction = Mathf.Sign(_degreesPerSecond);
            var turnDuration = 360f / Mathf.Abs(_degreesPerSecond);

            _tween = DOVirtual
                .Float(0f, 1f, turnDuration, progress => Apply(direction * progress * 360f))
                .SetEase(Ease.Linear)
                .SetLoops(-1, LoopType.Restart)
                .SetUpdate(true)
                .SetLink(gameObject);
        }

        public void Stop()
        {
            if (_tween == null)
            {
                return;
            }

            _tween.Kill();
            _tween = null;
            _target.localRotation = _restRotation;
        }

        private void Apply(float degrees)
        {
            _target.localRotation = _restRotation * Quaternion.Euler(0f, 0f, degrees);
        }

#if UNITY_EDITOR

        private void Reset()
        {
            _target = transform;
        }

#endif
    }
}
