using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Shared.UI.Effects
{
    [DisallowMultipleComponent]
    public class SparkleField : MonoBehaviour
    {
        [SerializeField] private List<Image> _sparkles = new List<Image>();
        [SerializeField] private float _period = 2.4f;
        [SerializeField] private float _minScale = 0.3f;
        [SerializeField] private float _maxScale = 1.2f;
        [SerializeField] private float _rotationDegrees = 45f;
        [SerializeField, Range(0f, 1f)] private float _peakAlpha = 1f;
        [SerializeField] private bool _playOnEnable = true;

        private readonly List<Tween> _tweens = new List<Tween>();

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
            Stop();

            var step = _period / _sparkles.Count;

            for (var index = 0; index < _sparkles.Count; index++)
            {
                var sparkle = _sparkles[index];
                Apply(sparkle, 0f);

                var tween = DOVirtual
                    .Float(0f, 1f, _period, progress => Apply(sparkle, progress))
                    .SetEase(Ease.Linear)
                    .SetDelay(step * index)
                    .SetLoops(-1, LoopType.Restart)
                    .SetUpdate(true)
                    .SetLink(gameObject);

                _tweens.Add(tween);
            }
        }

        public void Stop()
        {
            foreach (var tween in _tweens)
            {
                tween.Kill();
            }

            _tweens.Clear();

            foreach (var sparkle in _sparkles)
            {
                Apply(sparkle, 0f);
            }
        }

        private void Apply(Image sparkle, float progress)
        {
            var pulse = 1f - Mathf.Abs(progress * 2f - 1f);

            var color = sparkle.color;
            color.a = pulse * _peakAlpha;
            sparkle.color = color;

            var scale = Mathf.Lerp(_minScale, _maxScale, progress);
            sparkle.rectTransform.localScale = new Vector3(scale, scale, 1f);
            sparkle.rectTransform.localRotation = Quaternion.Euler(0f, 0f, _rotationDegrees * progress);
        }
    }
}
