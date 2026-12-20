using System;
using Features.Skins.Data;
using Shared.ContentLoading;
using Shared.Tools.Colors;
using Shared.UI;
using Shared.UI.Effects;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Skins.UI.Cards
{
    public class SkinCard : MonoBehaviour
    {
        public event Action<SkinCard> Clicked;

        public RectTransform IconArea => _iconArea;

        [Header("Base")]
        [SerializeField] private Button _button;
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private Image _frame;
        [SerializeField] private Image _innerLight;
        [SerializeField, Range(0f, 1f)] private float _innerLightAlpha = 0.22f;
        [SerializeField] private Image _floor;
        [SerializeField, Range(0f, 1f)] private float _floorAlpha = 0.45f;
        [SerializeField] private PulseGlow _floorPulse;
        [SerializeField] private bool _animateFloor = true;
        [SerializeField] private ScalePunch _appearPunch;
        [SerializeField] private RectTransform _iconArea;
        [SerializeField] private AsyncImage _icon;
        [SerializeField] private bool _hasFinish = true;
        [SerializeField] private bool _hasBadges;

        [Header("Details")]
        [SerializeField] private bool _hasDetails = true;
        [SerializeField] private GameObject _finishStatTrak;
        [SerializeField] private GameObject _finishSouvenir;
        [SerializeField] private GameObject _statTrakBadge;
        [SerializeField] private GameObject _souvenirBadge;
        [SerializeField] private TMP_Text _weaponName;
        [SerializeField] private TMP_Text _name;
        [SerializeField] private GameObject _priceRow;
        [SerializeField] private GameObject _priceRoot;
        [SerializeField] private TextedCurrencyView _price;
        [SerializeField] private GameObject _selection;

        [Header("States")]
        [SerializeField, Range(0f, 1f)] private float _dimmedAlpha = 0.4f;
        [SerializeField, Range(0f, 1f)] private float _unavailableAlpha = 0.3f;

        private bool _isDimmed;
        private bool _isInteractable = true;

        private void OnEnable()
        {
            if (_button != null)
            {
                _button.onClick.AddListener(ClickHandle);
            }
        }

        private void OnDisable()
        {
            if (_button != null)
            {
                _button.onClick.RemoveListener(ClickHandle);
            }
        }

        public void SetData(SkinCardData data)
        {
            ApplyRarity(data.RarityVisual.RarityMainColor);
            ApplyLoudness(data.Loudness);
            _icon.Bind(data.Icon);

            var finish = _hasFinish == true ? data.Finish : SkinFinish.None;
            _finishStatTrak.SetActive(finish == SkinFinish.StatTrak);
            _finishSouvenir.SetActive(finish == SkinFinish.Souvenir);

            if (_hasDetails == false && _hasBadges == false)
            {
                return;
            }

            _statTrakBadge.SetActive(data.IsStatTrak);
            _souvenirBadge.SetActive(data.IsSouvenir);

            if (_hasDetails == false)
            {
                return;
            }

            var hasWeaponName = string.IsNullOrEmpty(data.WeaponName) == false;
            _weaponName.gameObject.SetActive(hasWeaponName);
            _weaponName.text = data.WeaponName;
            _name.text = data.Name;

            _priceRoot.SetActive(data.HasPrice);
            _priceRow.SetActive(data.HasPrice);

            if (data.HasPrice == false)
            {
                return;
            }

            if (string.IsNullOrEmpty(data.PriceFormat) == true)
            {
                _price.SetView(data.Price.ToUnits());
                return;
            }

            _price.SetView(data.Price.ToUnits(), data.PriceFormat);
        }

        public void SetPrice(float price)
        {
            _price.SetView(price);
        }

        public void PlayAppear()
        {
            if (_appearPunch != null)
            {
                _appearPunch.Play();
            }
        }

        public void Clear()
        {
            _icon.Clear();
            _floorPulse.enabled = false;

            if (_appearPunch != null)
            {
                _appearPunch.Complete();
            }

            SetDimmed(false);
            SetInteractable(true);
            SetSelected(false);

            _finishStatTrak.SetActive(false);
            _finishSouvenir.SetActive(false);

            if (_hasDetails == false && _hasBadges == false)
            {
                return;
            }

            _statTrakBadge.SetActive(false);
            _souvenirBadge.SetActive(false);

            if (_hasDetails == false)
            {
                return;
            }

            _weaponName.text = string.Empty;
            _name.text = string.Empty;
            _priceRow.SetActive(false);
        }

        public void SetSelected(bool isSelected)
        {
            _selection.SetActive(isSelected);
        }

        public void SetDimmed(bool isDimmed)
        {
            _isDimmed = isDimmed;
            ApplyAlpha();
        }

        public void SetInteractable(bool isInteractable)
        {
            _isInteractable = isInteractable;

            if (_button != null)
            {
                _button.interactable = isInteractable;
            }

            ApplyAlpha();
        }

        private void ApplyRarity(Color rarityColor)
        {
            _frame.color = rarityColor;
            _innerLight.color = rarityColor.WithAlpha(_innerLightAlpha);

            _floorPulse.enabled = false;
            _floor.color = rarityColor.WithAlpha(_floorAlpha);
        }

        private void ApplyLoudness(SkinCardLoudness loudness)
        {
            _floorPulse.enabled = _animateFloor == true && loudness != SkinCardLoudness.Quiet;
        }

        private void ApplyAlpha()
        {
            var alpha = 1f;

            if (_isDimmed == true)
            {
                alpha = Mathf.Min(alpha, _dimmedAlpha);
            }

            if (_isInteractable == false)
            {
                alpha = Mathf.Min(alpha, _unavailableAlpha);
            }

            _canvasGroup.alpha = alpha;
        }

        private void ClickHandle()
        {
            Clicked?.Invoke(this);
        }
    }
}
