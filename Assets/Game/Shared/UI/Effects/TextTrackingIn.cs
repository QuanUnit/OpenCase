using DG.Tweening;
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

        private Tween _tween;

        private void OnDisable()
        {
            Stop();
        }

        public void Hide()
        {
            Stop();
            Apply(0f);
        }

        public Tween Play(float delay)
        {
            Stop();
            Apply(0f);

            _tween = DOVirtual
                .Float(0f, 1f, _duration, Apply)
                .SetDelay(delay)
                .SetEase(_ease)
                .SetUpdate(true)
                .SetLink(gameObject);

            return _tween;
        }

        public void Stop()
        {
            _tween?.Kill();
            _tween = null;
        }

        private void Apply(float progress)
        {
            _text.characterSpacing = Mathf.LerpUnclamped(_fromSpacing, _toSpacing, progress);
            _text.alpha = Mathf.Clamp01(progress);
        }
    }
}
