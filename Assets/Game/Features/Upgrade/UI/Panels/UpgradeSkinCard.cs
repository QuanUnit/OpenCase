using System;
using DG.Tweening;
using Features.Skins.Data;
using Features.Skins.UI.Cards;
using Shared.UI.Effects;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Upgrade.UI.Panels
{
    public class UpgradeSkinCard : MonoBehaviour
    {
        public event Action EmptyClicked;

        [SerializeField] private SkinCard _card;
        [SerializeField] private Button _emptyButton;
        [SerializeField] private GameObject _placeholder;
        [SerializeField] private RectTransform _shaker;
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private ScalePunch _winPunch;
        [SerializeField] private Image _lostVeil;

        [Header("Lost")]
        [SerializeField, Min(0f)] private float _shakeDuration = 0.5f;
        [SerializeField, Min(0f)] private float _shakeStrength = 24f;
        [SerializeField, Min(1)] private int _shakeVibrato = 22;
        [SerializeField, Range(0f, 180f)] private float _shakeRandomness = 90f;
        [SerializeField, Min(0f)] private float _fadeDuration = 0.6f;
        [SerializeField, Range(0f, 1f)] private float _lostAlpha = 0.3f;
        [SerializeField, Range(0.1f, 1f)] private float _lostScale = 0.85f;
        [SerializeField, Range(0f, 1f)] private float _lostVeilAlpha = 0.6f;
        [SerializeField] private Ease _fadeEase = Ease.InQuad;

        private Sequence _sequence;

        private void OnEnable()
        {
            if (_emptyButton != null)
            {
                _emptyButton.onClick.AddListener(EmptyButtonClickHandle);
            }
        }

        public void SetData(SkinCardData data)
        {
            ResetState();

            _card.gameObject.SetActive(true);
            _placeholder.SetActive(false);
            _card.SetData(data);
        }

        public void SetEmpty()
        {
            ResetState();

            _card.Clear();
            _card.gameObject.SetActive(false);
            _placeholder.SetActive(true);
        }

        public void PlayWin()
        {
            _winPunch.Play();
        }

        public void PlayLost()
        {
            _sequence?.Kill();
            _card.SetDimmed(true);

            _sequence = DOTween.Sequence()
                .Append(DOTween.Shake(GetShakePosition, SetShakePosition, _shakeDuration, _shakeStrength, _shakeVibrato, _shakeRandomness, true, true, ShakeRandomnessMode.Full))
                .Append(DOTween.To(GetAlpha, SetAlpha, _lostAlpha, _fadeDuration).SetEase(_fadeEase))
                .Join(_shaker.DOScale(_lostScale, _fadeDuration).SetEase(_fadeEase))
                .Join(DOTween.To(GetVeilAlpha, SetVeilAlpha, _lostVeilAlpha, _fadeDuration).SetEase(_fadeEase))
                .SetUpdate(true)
                .SetLink(gameObject);
        }

        public Tween CreateFadeOut(float duration)
        {
            return DOTween.To(GetAlpha, SetAlpha, 0f, duration);
        }

        public void PlayDimmed()
        {
            _sequence?.Kill();
            _card.SetDimmed(true);

            _sequence = DOTween.Sequence()
                .Append(DOTween.To(GetAlpha, SetAlpha, _lostAlpha, _fadeDuration).SetEase(_fadeEase))
                .SetUpdate(true)
                .SetLink(gameObject);
        }

        private Vector3 GetShakePosition()
        {
            return _shaker.anchoredPosition;
        }

        private void SetShakePosition(Vector3 position)
        {
            _shaker.anchoredPosition = position;
        }

        private float GetAlpha()
        {
            return _canvasGroup.alpha;
        }

        private void SetAlpha(float alpha)
        {
            _canvasGroup.alpha = alpha;
        }

        private float GetVeilAlpha()
        {
            return _lostVeil.color.a;
        }

        private void SetVeilAlpha(float alpha)
        {
            var color = _lostVeil.color;
            color.a = alpha;
            _lostVeil.color = color;
        }

        public void ResetState()
        {
            _sequence?.Kill();
            _sequence = null;

            _canvasGroup.alpha = 1f;
            _shaker.anchoredPosition = Vector2.zero;
            _shaker.localScale = Vector3.one;

            SetVeilAlpha(0f);
            _card.SetDimmed(false);
        }

        private void EmptyButtonClickHandle()
        {
            EmptyClicked?.Invoke();
        }

        private void OnDisable()
        {
            if (_emptyButton != null)
            {
                _emptyButton.onClick.RemoveListener(EmptyButtonClickHandle);
            }

            ResetState();
        }
    }
}
