using System;
using DG.Tweening;
using Features.Skins.Data;
using Features.Skins.UI.Cards;
using Shared.Economy;
using Shared.UI.Effects;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Inventory.UI.Panels
{
    public class SkinRevealSlot : MonoBehaviour
    {
        public event Action<SkinRevealSlot> SellClicked;

        public SkinCard Card => _card;

        [SerializeField] private SkinCard _card;
        [SerializeField] private CardFlip _flip;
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

        private Tween _flipTween;

        private void OnEnable()
        {
            _sellButton.onClick.AddListener(SellClickHandle);
        }

        private void OnDisable()
        {
            _sellButton.onClick.RemoveListener(SellClickHandle);
            _flipTween?.Kill();
            _flipTween = null;
        }

        public void SetData(SkinCardData data, float scale)
        {
            _card.SetData(data);
            _card.SetDimmed(false);

            _scaler.localScale = new Vector3(scale, scale, 1f);
            _cardArea.preferredWidth = _baseSize.x * scale;
            _cardArea.preferredHeight = _baseSize.y * scale;

            SetSellVisible(false);
            _sellButton.interactable = true;
            _sellFeedback.RestoreColors();
            _sellLabel.color = _sellTextColor;
            _sellLabel.text = string.Format(_sellFormat, NumberCounterFormatter.FormatMoney(data.Price.ToUnits()));
        }

        public void Clear()
        {
            _flipTween?.Kill();
            _flipTween = null;
            _card.Clear();
            SetSellVisible(false);
        }

        public Tween PlayFlip(float delay)
        {
            _flipTween?.Kill();
            _flipTween = _flip.Play(delay);

            return _flipTween;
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
