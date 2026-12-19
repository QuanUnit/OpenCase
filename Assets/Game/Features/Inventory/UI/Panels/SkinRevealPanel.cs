using System;
using System.Collections.Generic;
using DG.Tweening;
using Features.Inventory.Configs;
using Features.Inventory.Data;
using Features.Skins.Data;
using QCore.UISystem.Panels;
using Shared.Economy;
using Shared.Tools.Pooling;
using Shared.UI.Effects;
using Shared.UI.Theme;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Inventory.UI.Panels
{
    public class SkinRevealPanel : Panel
    {
        public event Action<int> SellClicked;
        public event Action SellAllClicked;
        public event Action KeepClicked;
        public event Action BestRevealed;

        [SerializeField] private SkinRevealSlot _slotPrefab;
        [SerializeField] private RectTransform _slotsRoot;
        [SerializeField] private Transform _inactiveRoot;

        [SerializeField] private CanvasGroup _headerGroup;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _caption;
        [SerializeField] private TextTrackingIn _titleTracking;
        [SerializeField] private TMP_Text _valueLine;
        [SerializeField] private UiTheme _theme;

        [SerializeField] private CanvasGroup _actionsGroup;
        [SerializeField] private RectTransform _actionsRow;
        [SerializeField] private Button _sellAllButton;
        [SerializeField] private TMP_Text _sellAllLabel;
        [SerializeField] private ButtonFeedback _sellAllFeedback;
        [SerializeField] private GameObject _sellAllGradient;
        [SerializeField] private CanvasGroup _sellAllInputGroup;
        [SerializeField] private Color _soldAllFillColor = new Color32(0x1B, 0x1F, 0x2A, 0xFF);
        [SerializeField] private Color _soldAllLabelColor = new Color32(0x8B, 0x93, 0xA5, 0xFF);
        [SerializeField] private Button _keepButton;
        [SerializeField] private string _sellAllFormat = "SELL ALL +{0}";
        [SerializeField] private string _soldAllFormat = "SOLD ALL +{0}";
        [SerializeField] private string _sellSingleFormat = "SELL +{0}";
        [SerializeField] private string _soldSingleFormat = "SOLD +{0}";

        [SerializeField] private RectTransform _effectsRoot;
        [SerializeField] private Image _lightBeam;
        [SerializeField] private Image _rays;
        [SerializeField] private RotateLoop _raysRotation;
        [SerializeField] private Image _raysSecondary;
        [SerializeField] private RotateLoop _raysSecondaryRotation;
        [SerializeField, Range(0f, 1f)] private float _raysSecondaryAlphaShare = 0.6f;
        [SerializeField] private MoneyBurst _burstSparks;
        [SerializeField] private ShockwaveRing _shockwave;
        [SerializeField] private Image _shockwaveImage;
        [SerializeField] private MoneyBurst _moneyBurst;
        [SerializeField] private ScreenFlash _screenFlash;

        private ComponentPool<SkinRevealSlot> _slotsPool;
        private readonly List<SkinRevealSlot> _slots = new List<SkinRevealSlot>();
        private Sequence _sequence;
        private readonly List<Tween> _fadeTweens = new List<Tween>();
        private SkinRevealConfig _config;
        private Color _sellAllLabelColor;
        private bool _isSingle;
        private SkinRevealValue _value;
        private SkinRevealValueFormatter _formatter;

        protected override void Awake()
        {
            base.Awake();

            _sellAllLabelColor = _sellAllLabel.color;

            _slotsPool = new ComponentPool<SkinRevealSlot>(_slotPrefab, _inactiveRoot);
        }

        private void OnEnable()
        {
            _sellAllButton.onClick.AddListener(SellAllClickHandle);
            _keepButton.onClick.AddListener(KeepClickHandle);
        }

        private void OnDisable()
        {
            _sellAllButton.onClick.RemoveListener(SellAllClickHandle);
            _keepButton.onClick.RemoveListener(KeepClickHandle);

            KillTweens();
        }

        public void Present(SkinRevealConfig config, IReadOnlyList<SkinCardData> cards, int bestIndex, string caption, string title, Color titleColor, SkinRevealValue value, SkinRevealValueFormatter formatter)
        {
            _config = config;
            _isSingle = cards.Count == 1;
            _value = value;
            _formatter = formatter;

            ClearSlots();
            ResetEffects();

            _caption.text = caption;
            _title.text = title;
            _title.color = titleColor;
            _titleTracking.Hide();
            _headerGroup.alpha = 0f;
            _actionsGroup.blocksRaycasts = false;
            ApplyValueRise(0f);
            ApplyActionsRise(0f);
            SetValueLine();

            var scale = config.GetCardScale(cards.Count);

            for (var index = 0; index < cards.Count; index++)
            {
                var slot = _slotsPool.Get(_slotsRoot);
                slot.SetData(cards[index], scale);
                slot.SetSellEnabled(_isSingle == false);
                slot.SellClicked += SlotSellClickHandle;
                _slots.Add(slot);
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate(_slotsRoot);
            Canvas.ForceUpdateCanvases();

            PlayReveal(cards[bestIndex], bestIndex, titleColor);
        }

        public void SetSellAll(bool isVisible, float amount)
        {
            _sellAllButton.gameObject.SetActive(isVisible);

            if (isVisible == true)
            {
                ApplySellAllLook(false);
                _sellAllButton.interactable = true;
                _sellAllLabel.text = string.Format(_isSingle == true ? _sellSingleFormat : _sellAllFormat, NumberCounterFormatter.FormatMoney(amount));
            }
        }

        public void ShowSellAllResult(float amount)
        {
            _sellAllButton.gameObject.SetActive(true);
            ApplySellAllLook(true);
            _sellAllLabel.text = string.Format(_isSingle == true ? _soldSingleFormat : _soldAllFormat, NumberCounterFormatter.FormatMoney(amount));
        }

        public void MarkSold(int index, Money amount)
        {
            if (amount > default(Money))
            {
                _slots[index].SetSold(amount);
                _slots[index].PlayPunch();
                _moneyBurst.PlayAt(_slots[index].Card.IconArea, _config.SellBurstCount);
            }
            else
            {
                _slots[index].SetUnavailable();
            }
        }

        private void PlayReveal(SkinCardData best, int bestIndex, Color rarityColor)
        {
            PositionEffects(_slots[bestIndex], rarityColor);
            _slots[bestIndex].Card.SetPrice(0f);

            _sequence?.Kill();
            _sequence = DOTween.Sequence().SetUpdate(true).SetLink(gameObject);

            var order = BuildAppearOrder(bestIndex);
            var revealTime = 0f;

            for (var position = 0; position < order.Count; position++)
            {
                var index = order[position];
                var delay = _config.StartDelay + position * _config.CascadeStep;
                var slot = _slots[index];

                slot
                    .PlayAppear(delay, _config.AppearDuration, _config.AppearStartScale)
                    .OnComplete(() => ShowSlotSell(slot));

                if (index == bestIndex)
                {
                    revealTime = delay + _config.AppearDuration * _config.RevealAppearShare;
                    _sequence.InsertCallback(revealTime, () =>
                    {
                        PlayBestEffects(best.Loudness, bestIndex, rarityColor);
                        BestRevealed?.Invoke();
                    });
                }
            }

            _sequence.Insert(0f, CreateFade(_headerGroup));
            _sequence.InsertCallback(revealTime, PlayTitle);
            _sequence.Insert(revealTime, CreatePriceCount(_slots[bestIndex], best.Price.ToUnits()));
            _sequence.Insert(revealTime + _config.ValueDelay, CreateRise(ApplyValueRise));
            _sequence.Insert(revealTime + _config.GetActionsDelay(best.Loudness), CreateRise(ApplyActionsRise).OnComplete(EnableActions));
        }

        private void PlayTitle()
        {
            _titleTracking.Play(0f);
        }

        private void ShowSlotSell(SkinRevealSlot slot)
        {
            if (_isSingle == false)
            {
                slot.ShowSell();
            }
        }

        private void SetValueLine()
        {
            var deltaColor = _value.IsLoss == true ? _theme.Danger : _theme.Success;

            _valueLine.text = string.Concat(
                _formatter.FormatInput(_value),
                _config.ValueArrow,
                "<color=#", ColorUtility.ToHtmlStringRGB(_theme.TextPrimary), ">", _formatter.FormatResult(_value.Result), "</color>  ",
                "<color=#", ColorUtility.ToHtmlStringRGB(deltaColor), ">", _formatter.FormatDelta(_value.Input, _value.Result), "</color>");
        }

        private Tween CreateFade(CanvasGroup group)
        {
            return DOVirtual.Float(0f, 1f, _config.ChromeFadeDuration, value => group.alpha = value);
        }

        private Tween CreateRise(TweenCallback<float> apply)
        {
            return DOVirtual.Float(0f, 1f, _config.RiseDuration, apply).SetEase(Ease.OutCubic);
        }

        private Tween CreatePriceCount(SkinRevealSlot slot, float price)
        {
            return DOVirtual
                .Float(0f, price, _config.PriceCountDuration, value => slot.Card.SetPrice(value))
                .SetEase(Ease.OutCubic);
        }

        private void ApplyValueRise(float progress)
        {
            _valueLine.alpha = progress;
            _valueLine.rectTransform.anchoredPosition = new Vector2(0f, -_config.ValueRiseOffset * (1f - progress));
        }

        private void ApplyActionsRise(float progress)
        {
            _actionsGroup.alpha = progress;
            _actionsRow.anchoredPosition = new Vector2(0f, -_config.ActionsRiseOffset * (1f - progress));
        }

        private RectTransform GetCardRect(SkinRevealSlot slot)
        {
            return (RectTransform)slot.Card.transform;
        }

        private List<int> BuildAppearOrder(int bestIndex)
        {
            var order = new List<int>();

            for (var index = 0; index < _slots.Count; index++)
            {
                if (index != bestIndex)
                {
                    order.Add(index);
                }
            }

            order.Add(bestIndex);

            return order;
        }

        private void PlayBestEffects(SkinCardLoudness loudness, int bestIndex, Color rarityColor)
        {
            if (loudness == SkinCardLoudness.Quiet)
            {
                return;
            }

            var slot = _slots[bestIndex];

            slot.PlayGlow(
                rarityColor,
                _config.GetGlowAlpha(loudness),
                _config.GlowRiseDuration,
                _config.GetAfterglowAlpha(loudness),
                _config.AfterglowFadeDuration);
            FadeImage(_lightBeam, _config.BeamAlpha, _config.BeamFadeDuration);
            _shockwave.Play(_config.GetRingScale(loudness), _config.GetRingDuration(loudness));

            if (loudness != SkinCardLoudness.Loud)
            {
                return;
            }

            PlayRays(_rays, _raysRotation, _config.RaysAlpha);
            PlayRays(_raysSecondary, _raysSecondaryRotation, _config.RaysAlpha * _raysSecondaryAlphaShare);

            _burstSparks.PlayAt(GetCardRect(slot), _config.BurstSparkCount, rarityColor);
            _screenFlash.Play(rarityColor, _config.FlashPeakAlpha);
        }

        private void PlayRays(Image rays, RotateLoop rotation, float alpha)
        {
            rays.gameObject.SetActive(true);
            rotation.Play();
            FadeImage(rays, alpha, _config.RaysFadeDuration);

            var startScale = _config.RaysStartScale;
            var rect = rays.rectTransform;

            var tween = DOVirtual
                .Float(startScale, 1f, _config.RaysFadeDuration, value => rect.localScale = new Vector3(value, value, 1f))
                .SetEase(Ease.OutCubic)
                .SetUpdate(true)
                .SetLink(gameObject);

            _fadeTweens.Add(tween);
        }

        private void PositionEffects(SkinRevealSlot slot, Color rarityColor)
        {
            var cardRect = GetCardRect(slot);

            _effectsRoot.position = cardRect.TransformPoint(cardRect.rect.center);

            var beamColor = rarityColor;
            beamColor.a = 0f;
            _lightBeam.color = beamColor;
            _lightBeam.gameObject.SetActive(true);

            var raysColor = rarityColor;
            raysColor.a = 0f;
            _rays.color = raysColor;
            _raysSecondary.color = raysColor;

            var ringColor = rarityColor;
            ringColor.a = 0f;
            _shockwaveImage.color = ringColor;
        }

        private void FadeImage(Image image, float alpha, float duration)
        {
            var color = image.color;
            var startAlpha = color.a;

            var tween = DOVirtual
                .Float(startAlpha, alpha, duration, value =>
                {
                    var current = image.color;
                    current.a = value;
                    image.color = current;
                })
                .SetUpdate(true)
                .SetLink(gameObject);

            _fadeTweens.Add(tween);
        }

        private void KillTweens()
        {
            _sequence?.Kill();
            _sequence = null;

            foreach (var tween in _fadeTweens)
            {
                tween.Kill();
            }

            _fadeTweens.Clear();
        }

        private void ResetEffects()
        {
            KillTweens();

            _lightBeam.gameObject.SetActive(false);
            _rays.gameObject.SetActive(false);
            _raysRotation.Stop();
            _raysSecondary.gameObject.SetActive(false);
            _raysSecondaryRotation.Stop();
        }

        private void ApplySellAllLook(bool isSold)
        {
            if (isSold == true)
            {
                _sellAllFeedback.SetColors(_soldAllFillColor, _soldAllFillColor);
                _sellAllGradient.SetActive(false);
                _sellAllInputGroup.blocksRaycasts = false;
                _sellAllLabel.color = _soldAllLabelColor;
            }
            else
            {
                _sellAllFeedback.RestoreColors();
                _sellAllGradient.SetActive(true);
                _sellAllInputGroup.blocksRaycasts = true;
                _sellAllLabel.color = _sellAllLabelColor;
            }
        }

        private void EnableActions()
        {
            _actionsGroup.blocksRaycasts = true;
        }

        private void ClearSlots()
        {
            foreach (var slot in _slots)
            {
                slot.SellClicked -= SlotSellClickHandle;
                slot.Clear();
            }

            _slots.Clear();
            _slotsPool.ReleaseAll();
        }

        private void SlotSellClickHandle(SkinRevealSlot slot)
        {
            SellClicked?.Invoke(_slots.IndexOf(slot));
        }

        private void SellAllClickHandle()
        {
            SellAllClicked?.Invoke();
        }

        private void KeepClickHandle()
        {
            KeepClicked?.Invoke();
        }
    }
}
