using DG.Tweening;
using Shared.UI.Effects;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Contracts.UI.Panels
{
    public class ContractSignatureStatus : MonoBehaviour
    {
        [SerializeField] private GameObject _hint;
        [SerializeField] private RectTransform _inkFill;
        [SerializeField] private Image _inkFillImage;
        [SerializeField] private Color _inkFillColor = new Color32(0xFF, 0x8A, 0x1F, 0xFF);
        [SerializeField] private Color _inkFillReadyColor = new Color32(0x33, 0xC4, 0x7A, 0xFF);
        [SerializeField] private TMP_Text _label;
        [SerializeField] private string _labelText = "SIGN TO CONFIRM";
        [SerializeField] private string _labelReadyText = "READY";
        [SerializeField] private Color _labelColor = new Color32(0x8B, 0x93, 0xA5, 0xFF);
        [SerializeField] private Color _labelReadyColor = new Color32(0x33, 0xC4, 0x7A, 0xFF);
        [SerializeField] private CanvasGroup _stamp;
        [SerializeField] private float _stampStartScale = 1.8f;
        [SerializeField] private float _stampDuration = 0.25f;
        [SerializeField] private Ease _stampEase = Ease.OutBack;
        [SerializeField] private PulseGlow _confirmPulse;

        private bool _isReady;
        private Sequence _stampTween;

        public void ResetView()
        {
            _isReady = false;
            _stampTween?.Kill();

            _hint.SetActive(true);
            SetInkFill(0f);
            _inkFillImage.color = _inkFillColor;
            _label.text = _labelText;
            _label.color = _labelColor;
            _stamp.alpha = 0f;
            _stamp.transform.localScale = Vector3.one;
            _confirmPulse.Stop();
            _confirmPulse.gameObject.SetActive(false);
        }

        public void SetProgress(float progress, bool hasInk)
        {
            _hint.SetActive(hasInk == false);
            SetInkFill(progress);

            var isReady = progress >= 1f;

            if (isReady == _isReady)
            {
                return;
            }

            _isReady = isReady;

            _inkFillImage.color = isReady == true ? _inkFillReadyColor : _inkFillColor;
            _label.text = isReady == true ? _labelReadyText : _labelText;
            _label.color = isReady == true ? _labelReadyColor : _labelColor;
            _confirmPulse.gameObject.SetActive(isReady);

            if (isReady == true)
            {
                _confirmPulse.Play();
                PlayStamp();

                return;
            }

            _confirmPulse.Stop();
            _stampTween?.Kill();
            _stamp.alpha = 0f;
        }

        private void SetInkFill(float progress)
        {
            _inkFill.anchorMax = new Vector2(progress, _inkFill.anchorMax.y);
        }

        private void PlayStamp()
        {
            _stampTween?.Kill();

            _stamp.alpha = 0f;
            _stamp.transform.localScale = Vector3.one * _stampStartScale;

            _stampTween = DOTween.Sequence()
                .Join(DOTween.To(() => _stamp.alpha, value => _stamp.alpha = value, 1f, _stampDuration))
                .Join(_stamp.transform.DOScale(Vector3.one, _stampDuration).SetEase(_stampEase))
                .SetUpdate(true)
                .SetLink(gameObject);
        }

        private void OnDisable()
        {
            _stampTween?.Kill();
        }
    }
}
