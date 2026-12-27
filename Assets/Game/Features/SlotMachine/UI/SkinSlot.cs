using System;
using System.Collections.Generic;
using DG.Tweening;
using Features.Skins.Data;
using Features.Skins.UI.Cards;
using Features.SlotMachine.Configs;
using Features.SlotMachine.Data;
using Shared.Economy;
using Shared.Tools.Colors;
using Shared.UI.Effects;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Features.SlotMachine.UI
{
    public class SkinSlot : Slot
    {
        public event Action<SkinSlot> SellClicked;

        [Header("Base")]
        [SerializeField] private HorizontalSlotMachineConfig _slotMachineConfig;
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private SkinCard _card;

        [Header("Frame")]
        [FormerlySerializedAs("_winOutline")]
        [SerializeField] private Image _outline;
        [SerializeField, Range(0f, 1f)] private float _outlineAlpha = 0.8f;
        [SerializeField] private Image _pulseFrame;
        [FormerlySerializedAs("_winGlow")]
        [SerializeField] private PulseGlow _pulse;
        [FormerlySerializedAs("_winPunch")]
        [SerializeField] private ScalePunch _punch;

        [Header("Info")]
        [SerializeField] private RectTransform _info;
        [SerializeField] private RectTransform _infoContent;
        [SerializeField] private SkinSlotInfoLayout _infoLayout;
        [SerializeField] private List<CanvasGroup> _infoRows = new List<CanvasGroup>();
        [SerializeField] private float _infoLeftPadding = 6f;
        [SerializeField] private float _infoAppearOffset = 10f;
        [SerializeField] private float _infoAppearDuration = 0.3f;
        [SerializeField] private float _infoAppearStep = 0.05f;
        [SerializeField] private GameObject _statTrakChip;
        [SerializeField] private GameObject _souvenirChip;
        [SerializeField] private TMP_Text _rarity;
        [SerializeField] private TMP_Text _weaponName;
        [SerializeField] private TMP_Text _name;
        [SerializeField] private NumberCounter _price;

        [Header("Finish")]
        [SerializeField] private CanvasGroup _finishGroup;
        [SerializeField] private GameObject _statTrakFinish;
        [SerializeField] private GameObject _souvenirFinish;
        [SerializeField] private float _finishAppearDelay = 0.2f;
        [SerializeField] private float _finishAppearDuration = 0.5f;

        [Header("Sell")]
        [SerializeField] private CanvasGroup _sellGroup;
        [SerializeField] private Button _sellButton;
        [SerializeField] private ButtonFeedback _sellFeedback;
        [SerializeField] private TMP_Text _sellLabel;
        [SerializeField] private string _sellText = "SELL";
        [SerializeField] private string _soldText = "SOLD";
        [SerializeField] private Color _sellTextColor = Color.black;
        [SerializeField] private Color _soldColor = Color.gray;
        [SerializeField] private Color _soldTextColor = Color.white;

        [Header("States")]
        [SerializeField, Range(0f, 1f)] private float _soldAlpha = 0.55f;
        [SerializeField] private float _fadeDuration = 0.4f;

        private Vector2? _designSize;
        private Tween _alphaTween;
        private Sequence _detailsSequence;

        private void OnEnable()
        {
            _sellButton.onClick.AddListener(SellClickHandle);
        }

        private void OnDisable()
        {
            _sellButton.onClick.RemoveListener(SellClickHandle);
        }

        public void SetData(SkinCardData data)
        {
            _card.SetData(data);
        }

        public void ShowDetails(SkinCardData data, Money sellPrice, string rarityTitle, SlotRevealSize revealSize)
        {
            KillDetails();
            _alphaTween?.Kill();
            _alphaTween = null;
            _canvasGroup.alpha = 1f;

            var rarityColor = data.RarityVisual.RarityMainColor;
            var finish = data.Finish;

            _statTrakChip.SetActive(finish == SkinFinish.StatTrak);
            _souvenirChip.SetActive(finish == SkinFinish.Souvenir);
            _rarity.text = rarityTitle;
            _rarity.color = rarityColor;
            _weaponName.text = data.WeaponName;
            _name.text = data.Name;
            RestoreSell();

            ApplyRevealSize(revealSize);
            _infoContent.anchoredPosition = new Vector2(-_infoAppearOffset, _infoContent.anchoredPosition.y);

            foreach (var row in _infoRows)
            {
                row.alpha = 0f;
            }

            _info.gameObject.SetActive(true);

            _outline.color = rarityColor.WithAlpha(0f);
            _outline.gameObject.SetActive(true);
            _pulseFrame.color = rarityColor.WithAlpha(_pulseFrame.color.a);

            _finishGroup.alpha = 0f;
            _finishGroup.gameObject.SetActive(true);
            _statTrakFinish.SetActive(finish == SkinFinish.StatTrak);
            _souvenirFinish.SetActive(finish == SkinFinish.Souvenir);

            _price.SetValueImmediately(0f);
            _price.SetValue(sellPrice.ToUnits());

            _detailsSequence = DOTween.Sequence()
                .Insert(0f, DOTween.To(() => _outline.color.a, alpha => _outline.color = _outline.color.WithAlpha(alpha), _outlineAlpha, _fadeDuration))
                .Insert(_finishAppearDelay, DOTween.To(() => _finishGroup.alpha, alpha => _finishGroup.alpha = alpha, 1f, _finishAppearDuration))
                .Insert(0f, DOTween.To(() => _infoContent.anchoredPosition.x, SetInfoContentX, 0f, _infoAppearDuration));

            for (var index = 0; index < _infoRows.Count; index++)
            {
                var row = _infoRows[index];
                var fade = DOTween.To(() => row.alpha, alpha => row.alpha = alpha, 1f, _infoAppearDuration);
                _detailsSequence.Insert(_infoAppearStep * index, fade);
            }

            _detailsSequence
                .SetUpdate(true)
                .SetLink(gameObject);
        }

        public void ApplyRevealSize(SlotRevealSize revealSize)
        {
            _info.offsetMin = new Vector2(revealSize.MediaWidth + _infoLeftPadding, _info.offsetMin.y);

            var rootCanvas = _info.GetComponentInParent<Canvas>().rootCanvas;
            var effectiveScale = transform.lossyScale.x / rootCanvas.transform.lossyScale.x;
            var textScale = Mathf.Max(effectiveScale, _slotMachineConfig.MinInfoTextScale);

            ApplyInfoTextScale(revealSize, textScale / effectiveScale);
            _infoLayout.Apply(revealSize.Mode, textScale);
        }

        public void PlayLoudness(SkinCardLoudness loudness)
        {
            if (loudness == SkinCardLoudness.Quiet)
            {
                return;
            }

            _pulse.Play();
        }

        public void PlayBestPunch()
        {
            _punch.Play();
        }

        public void SetSold()
        {
            _detailsSequence?.Complete();
            _detailsSequence = null;
            _pulse.Stop();
            _sellGroup.blocksRaycasts = false;
            _sellFeedback.SetColors(_soldColor, _soldColor);
            _sellLabel.color = _soldTextColor;
            _sellLabel.text = _soldText;

            FadeTo(_soldAlpha, _fadeDuration);
        }

        public override void SetDimmed(bool isDimmed, bool isImmediate)
        {
            var targetAlpha = isDimmed == true ? _slotMachineConfig.DimmedAlpha : 1f;

            if (isImmediate == true)
            {
                _alphaTween?.Kill();
                _alphaTween = null;
                _canvasGroup.alpha = targetAlpha;

                return;
            }

            FadeTo(targetAlpha, _slotMachineConfig.RevealDuration);
        }

        public override void ResetState()
        {
            _alphaTween?.Kill();
            _alphaTween = null;
            KillDetails();

            _designSize ??= new Vector2(LayoutElement.preferredWidth, LayoutElement.preferredHeight);

            _canvasGroup.alpha = 1f;
            LayoutElement.preferredWidth = _designSize.Value.x;
            LayoutElement.preferredHeight = _designSize.Value.y;

            _pulse.Stop();
            _punch.Complete();
            _outline.gameObject.SetActive(false);
            _info.gameObject.SetActive(false);
            _statTrakFinish.SetActive(false);
            _souvenirFinish.SetActive(false);
            _finishGroup.alpha = 0f;
            _finishGroup.gameObject.SetActive(false);
            _infoContent.localScale = Vector3.one;
            _infoContent.sizeDelta = Vector2.zero;

            if (_infoLayout.Mode != SlotRevealMode.Landscape)
            {
                _infoLayout.Apply(SlotRevealMode.Landscape, 1f);
            }

            RestoreSell();
        }

        private void RestoreSell()
        {
            _sellGroup.blocksRaycasts = true;
            _sellFeedback.RestoreColors();
            _sellLabel.color = _sellTextColor;
            _sellLabel.text = _sellText;
        }

        private void ApplyInfoTextScale(SlotRevealSize revealSize, float compensation)
        {
            var infoWidth = revealSize.Size.x - _info.offsetMin.x + _info.offsetMax.x;
            var infoHeight = revealSize.Size.y - _info.offsetMin.y + _info.offsetMax.y;
            var shrink = 1f / compensation - 1f;

            _infoContent.localScale = new Vector3(compensation, compensation, 1f);
            _infoContent.sizeDelta = new Vector2(infoWidth * shrink, infoHeight * shrink);
        }

        private void FadeTo(float alpha, float duration)
        {
            _alphaTween?.Kill();
            _alphaTween = DOTween.To(() => _canvasGroup.alpha, value => _canvasGroup.alpha = value, alpha, duration)
                .SetUpdate(true)
                .SetLink(gameObject);
        }

        private void KillDetails()
        {
            _detailsSequence?.Kill();
            _detailsSequence = null;
        }

        private void SetInfoContentX(float x)
        {
            _infoContent.anchoredPosition = new Vector2(x, _infoContent.anchoredPosition.y);
        }

        private void SellClickHandle()
        {
            SellClicked?.Invoke(this);
        }
    }
}
