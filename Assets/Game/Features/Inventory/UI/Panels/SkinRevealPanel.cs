using System;
using System.Collections.Generic;
using DG.Tweening;
using Features.Inventory.Configs;
using Features.Skins.Data;
using QCore.UISystem.Panels;
using Shared.Economy;
using Shared.Tools.Pooling;
using Shared.UI.Effects;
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
        public event Action RepeatClicked;

        [SerializeField] private SkinRevealSlot _slotPrefab;
        [SerializeField] private RectTransform _slotsRoot;
        [SerializeField] private Transform _inactiveRoot;

        [SerializeField] private CanvasGroup _headerGroup;
        [SerializeField] private TMP_Text _title;

        [SerializeField] private CanvasGroup _actionsGroup;
        [SerializeField] private Button _sellAllButton;
        [SerializeField] private TMP_Text _sellAllLabel;
        [SerializeField] private ButtonFeedback _sellAllFeedback;
        [SerializeField] private GameObject _sellAllGradient;
        [SerializeField] private CanvasGroup _sellAllInputGroup;
        [SerializeField] private Color _soldAllFillColor = new Color32(0x1D, 0x21, 0x2C, 0xFF);
        [SerializeField] private Color _soldAllLabelColor = new Color32(0x8A, 0x93, 0xA6, 0xFF);
        [SerializeField] private Button _keepButton;
        [SerializeField] private Button _repeatButton;
        [SerializeField] private TMP_Text _repeatLabel;
        [SerializeField] private string _sellAllFormat = "SELL ALL +{0}";
        [SerializeField] private string _soldAllFormat = "SOLD ALL +{0}";
        [SerializeField] private string _repeatFormat = "OPEN AGAIN · {0}";

        [SerializeField] private RectTransform _effectsRoot;
        [SerializeField] private Image _lightBeam;
        [SerializeField] private Image _rays;
        [SerializeField] private RotateLoop _raysRotation;
        [SerializeField] private ShockwaveRing _shockwave;
        [SerializeField] private Image _shockwaveImage;
        [SerializeField] private MoneyBurst _moneyBurst;
        [SerializeField] private ScreenFlash _screenFlash;

        private ComponentPool<SkinRevealSlot> _slotsPool;
        private readonly List<SkinRevealSlot> _slots = new List<SkinRevealSlot>();
        private Sequence _sequence;
        private readonly List<Tween> _fadeTweens = new List<Tween>();
        private readonly Vector3[] _corners = new Vector3[4];
        private SkinRevealConfig _config;
        private Color _sellAllLabelColor;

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
            _repeatButton.onClick.AddListener(RepeatClickHandle);
        }

        private void OnDisable()
        {
            _sellAllButton.onClick.RemoveListener(SellAllClickHandle);
            _keepButton.onClick.RemoveListener(KeepClickHandle);
            _repeatButton.onClick.RemoveListener(RepeatClickHandle);

            KillTweens();
        }

        public void Present(SkinRevealConfig config, IReadOnlyList<SkinCardData> cards, int bestIndex, string title, Color titleColor)
        {
            _config = config;

            ClearSlots();
            ResetEffects();

            _title.text = title;
            _title.color = titleColor;
            _headerGroup.alpha = 0f;
            _actionsGroup.alpha = 0f;
            _actionsGroup.blocksRaycasts = false;

            var scale = config.GetCardScale(cards.Count);

            for (var index = 0; index < cards.Count; index++)
            {
                var slot = _slotsPool.Get(_slotsRoot);
                slot.SetData(cards[index], scale);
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
                _sellAllLabel.text = string.Format(_sellAllFormat, NumberCounterFormatter.FormatMoney(amount));
            }
        }

        public void ShowSellAllResult(float amount)
        {
            _sellAllButton.gameObject.SetActive(true);
            ApplySellAllLook(true);
            _sellAllLabel.text = string.Format(_soldAllFormat, NumberCounterFormatter.FormatMoney(amount));
        }

        public void SetRepeat(bool isVisible, float price, bool isInteractable)
        {
            _repeatButton.gameObject.SetActive(isVisible);

            if (isVisible == false)
            {
                return;
            }

            _repeatButton.interactable = isInteractable;
            _repeatLabel.text = string.Format(_repeatFormat, NumberCounterFormatter.FormatMoney(price));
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

            _sequence?.Kill();
            _sequence = DOTween.Sequence().SetUpdate(true).SetLink(gameObject);

            var order = BuildFlipOrder(bestIndex);
            var bestFlipEnd = 0f;

            for (var position = 0; position < order.Count; position++)
            {
                var index = order[position];
                var delay = _config.StartDelay + position * _config.CascadeStep;
                var slot = _slots[index];
                var flip = slot.PlayFlip(delay);

                if (index == bestIndex)
                {
                    flip.OnComplete(() =>
                    {
                        slot.ShowSell();
                        PlayBestEffects(best.Loudness, bestIndex, rarityColor);
                    });

                    bestFlipEnd = delay + flip.Duration(false);
                }
                else
                {
                    flip.OnComplete(slot.ShowSell);
                }
            }

            _sequence.Insert(0f, CreateFade(_headerGroup));
            _sequence.Insert(bestFlipEnd, CreateFade(_actionsGroup).OnComplete(EnableActions));
        }

        private Tween CreateFade(CanvasGroup group)
        {
            return DOVirtual.Float(0f, 1f, _config.ChromeFadeDuration, value => group.alpha = value);
        }

        private List<int> BuildFlipOrder(int bestIndex)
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
            var slot = _slots[bestIndex];

            FadeImage(_lightBeam, _config.BeamAlpha, _config.BeamFadeDuration);

            if (loudness == SkinCardLoudness.Quiet)
            {
                return;
            }

            slot.PlayPunch();

            if (loudness != SkinCardLoudness.Loud)
            {
                return;
            }

            _rays.gameObject.SetActive(true);
            _raysRotation.Play();
            FadeImage(_rays, _config.RaysAlpha, _config.RaysFadeDuration);

            _shockwave.Play();
            _moneyBurst.PlayAt(slot.Card.IconArea, _config.LoudBurstCount);
            _screenFlash.Play(rarityColor);
        }

        private void PositionEffects(SkinRevealSlot slot, Color rarityColor)
        {
            var iconArea = slot.Card.IconArea;
            var center = iconArea.TransformPoint(iconArea.rect.center);

            _effectsRoot.position = center;

            var beamColor = rarityColor;
            beamColor.a = 0f;
            _lightBeam.color = beamColor;
            _lightBeam.gameObject.SetActive(true);

            var raysColor = rarityColor;
            raysColor.a = 0f;
            _rays.color = raysColor;

            var ringColor = rarityColor;
            ringColor.a = 0f;
            _shockwaveImage.color = ringColor;

            var cardTop = (RectTransform)slot.Card.transform;
            cardTop.GetWorldCorners(_corners);

            var beamRect = _lightBeam.rectTransform;
            var topCenter = (_corners[1] + _corners[2]) * 0.5f;
            beamRect.position = topCenter;
            beamRect.anchoredPosition += new Vector2(0f, _config.BeamTopOffset);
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

        private void RepeatClickHandle()
        {
            RepeatClicked?.Invoke();
        }
    }
}
