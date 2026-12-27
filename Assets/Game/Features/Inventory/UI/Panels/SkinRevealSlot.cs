using System;
using DG.Tweening;
using Features.Skins.Data;
using Features.Skins.UI.Cards;
using Shared.Economy;
using Shared.UI.Effects;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Features.Inventory.UI.Panels
{
    public class SkinRevealSlot : MonoBehaviour
    {
        public event Action<SkinRevealSlot> SellClicked;

        public SkinCard Card => _card;
        public Vector2 BaseSize => _baseSize;

        [SerializeField] private SkinCard _card;
        [SerializeField] private ScalePunch _punch;
        [SerializeField] private RectTransform _scaler;
        [SerializeField] private LayoutElement _cardArea;
        [SerializeField] private Vector2 _baseSize = new Vector2(400f, 540f);
        [SerializeField] private CanvasGroup _sellGroup;
        [SerializeField] private Button _sellButton;
        [SerializeField] private TMP_Text _sellLabel;
        [SerializeField] private ButtonFeedback _sellFeedback;
        [SerializeField] private Color _soldColor = Color.gray;
        [SerializeField] private Color _sellTextColor = Color.black;
        [SerializeField] private Color _soldTextColor = Color.white;
        [SerializeField] private string _sellFormat = "SELL +{0}";
        [SerializeField] private string _soldFormat = "SOLD +{0}";
        [FormerlySerializedAs("_chargeGlow")]
        [SerializeField] private Image _glow;
        [FormerlySerializedAs("_shakeRoot")]
        [SerializeField] private RectTransform _appearRoot;
        [SerializeField] private CanvasGroup _appearGroup;

        private Tween _appearTween;
        private float _appearStartScale = 1f;
        private Sequence _glowSequence;

        private void OnEnable()
        {
            _sellButton.onClick.AddListener(SellClickHandle);
        }

        private void OnDisable()
        {
            _sellButton.onClick.RemoveListener(SellClickHandle);
            StopAll();
        }

        public void SetData(SkinCardData data, float scale)
        {
            _card.SetData(data);
            _card.SetDimmed(false);

            SetScale(scale);

            StopAll();
            SetSellVisible(false);
            _sellButton.interactable = true;
            _sellFeedback.RestoreColors();
            _sellLabel.color = _sellTextColor;
            _sellLabel.text = string.Format(_sellFormat, NumberCounterFormatter.FormatMoney(data.Price.ToUnits()));
        }

        public void SetScale(float scale)
        {
            _scaler.localScale = new Vector3(scale, scale, 1f);
            _cardArea.preferredWidth = _baseSize.x * scale;
            _cardArea.preferredHeight = _baseSize.y * scale;
        }

        public void Clear()
        {
            StopAll();
            _card.Clear();
            SetSellVisible(false);
        }

        public Tween PlayAppear(float delay, float duration, float startScale)
        {
            _appearTween?.Kill();

            _appearStartScale = startScale;
            ApplyAppear(0f);

            _appearTween = DOVirtual
                .Float(0f, 1f, duration, ApplyAppear)
                .SetEase(Ease.OutBack)
                .SetDelay(delay)
                .SetUpdate(true)
                .SetLink(gameObject);

            return _appearTween;
        }

        public void SetSellEnabled(bool isEnabled)
        {
            _sellGroup.gameObject.SetActive(isEnabled);
        }

        public void PlayGlow(Color color, float peakAlpha, float riseDuration, float settleAlpha, float settleDuration)
        {
            StopGlow();
            SetGlowAlpha(color, 0f);

            _glowSequence = DOTween.Sequence()
                .Append(CreateGlowTween(0f, peakAlpha, riseDuration).SetEase(Ease.OutQuad))
                .Append(CreateGlowTween(peakAlpha, settleAlpha, settleDuration).SetEase(Ease.InOutQuad))
                .SetUpdate(true)
                .SetLink(gameObject);
        }

        public void ShowSell()
        {
            SetSellVisible(true);
        }

        public void PlayPunch()
        {
            _punch.Play();
        }

        public void SetSold(Money amount)
        {
            _sellGroup.blocksRaycasts = false;
            _card.SetDimmed(true);
            _sellFeedback.SetColors(_soldColor, _soldColor);
            _sellLabel.color = _soldTextColor;
            _sellLabel.text = string.Format(_soldFormat, NumberCounterFormatter.FormatMoney(amount.ToUnits()));
        }

        public void SetUnavailable()
        {
            SetSellVisible(false);
            _card.SetDimmed(true);
        }

        private Tween CreateGlowTween(float from, float to, float duration)
        {
            return DOVirtual.Float(from, to, duration, value =>
            {
                var color = _glow.color;
                color.a = value;
                _glow.color = color;
            });
        }

        private void ApplyAppear(float progress)
        {
            var scale = Mathf.LerpUnclamped(_appearStartScale, 1f, progress);

            _appearGroup.alpha = Mathf.Clamp01(progress);
            _appearRoot.localScale = new Vector3(scale, scale, 1f);
        }

        private void StopAll()
        {
            _appearTween?.Kill();
            _appearTween = null;

            StopGlow();
            _appearGroup.alpha = 1f;
            _appearRoot.localScale = Vector3.one;
        }

        private void SetGlowAlpha(Color color, float alpha)
        {
            color.a = alpha;
            _glow.color = color;
        }

        private void StopGlow()
        {
            _glowSequence?.Kill();
            _glowSequence = null;

            SetGlowAlpha(_glow.color, 0f);
        }

        private void SetSellVisible(bool isVisible)
        {
            _sellGroup.alpha = isVisible == true ? 1f : 0f;
            _sellGroup.blocksRaycasts = isVisible;
        }

        private void SellClickHandle()
        {
            SellClicked?.Invoke(this);
        }
    }
}
