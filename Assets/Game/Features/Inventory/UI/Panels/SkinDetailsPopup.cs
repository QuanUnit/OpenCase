using System;
using Features.Skins.Data;
using Features.Skins.UI.Cards;
using QCore.UISystem.Panels;
using Shared.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Inventory.UI.Panels
{
    public class SkinDetailsPopup : Panel
    {
        public event Action CloseClicked;
        public event Action SellClicked;

        [SerializeField] private Button _backdropButton;
        [SerializeField] private Button _closeButton;
        [SerializeField] private Button _sellButton;
        [SerializeField] private SkinCard _scene;
        [SerializeField] private TMP_Text _weaponName;
        [SerializeField] private TMP_Text _skinName;
        [SerializeField] private GameObject _statTrakChip;
        [SerializeField] private GameObject _souvenirChip;
        [SerializeField] private GameObject _wearChip;
        [SerializeField] private TMP_Text _wearName;
        [SerializeField] private GameObject _floatRoot;
        [SerializeField] private RectTransform _floatMarker;
        [SerializeField] private TMP_Text _floatValue;
        [SerializeField] private TextedCurrencyView _price;

        public void SetView(SkinCardData data)
        {
            _scene.SetData(data);

            var hasWeaponName = string.IsNullOrEmpty(data.WeaponName) == false;

            _weaponName.gameObject.SetActive(hasWeaponName);
            _weaponName.text = data.WeaponName;
            _skinName.text = data.Name;

            _statTrakChip.SetActive(data.IsStatTrak);
            _souvenirChip.SetActive(data.IsSouvenir);

            var hasWear = string.IsNullOrEmpty(data.WearName) == false;
            _wearChip.SetActive(hasWear);
            _wearName.text = data.WearName;

            _floatRoot.SetActive(data.HasFloat);

            if (data.HasFloat == true)
            {
                SetFloat(data.FloatValue);
            }

            _price.SetView(data.Price.ToUnits());
        }

        private void SetFloat(float value)
        {
            var position = Mathf.Clamp01(value);

            var minAnchor = _floatMarker.anchorMin;
            var maxAnchor = _floatMarker.anchorMax;
            minAnchor.x = position;
            maxAnchor.x = position;
            _floatMarker.anchorMin = minAnchor;
            _floatMarker.anchorMax = maxAnchor;
            _floatMarker.anchoredPosition = Vector2.zero;

            _floatValue.SetText($"{value:F4}");
        }

        private void OnEnable()
        {
            _backdropButton.onClick.AddListener(CloseClickHandle);
            _closeButton.onClick.AddListener(CloseClickHandle);
            _sellButton.onClick.AddListener(SellClickHandle);
        }

        private void OnDisable()
        {
            _backdropButton.onClick.RemoveListener(CloseClickHandle);
            _closeButton.onClick.RemoveListener(CloseClickHandle);
            _sellButton.onClick.RemoveListener(SellClickHandle);
        }

        private void SellClickHandle()
        {
            SellClicked?.Invoke();
        }

        private void CloseClickHandle()
        {
            CloseClicked?.Invoke();
        }
    }
}
