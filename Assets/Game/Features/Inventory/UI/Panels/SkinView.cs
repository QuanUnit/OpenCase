using System;
using Shared.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Inventory.UI.Panels
{
    public class SkinView : MonoBehaviour
    {
        public event Action<SkinView> Clicked; 

        public float Price { get; private set; }
        
        [SerializeField] private TMP_Text _name;
        [SerializeField] private TextedCurrencyView _price;
        [SerializeField] private Image _icon;
        [SerializeField] private Image _rarity;
        [SerializeField] private Button _button;
        [SerializeField] private Image _rarityGlow;
        [SerializeField, Range(0f, 1f)] private float _rarityGlowAlpha = 0.3f;
        [SerializeField] private GameObject _statTrakBadge;
        [SerializeField] private GameObject _souvenirBadge;
        [SerializeField] private GameObject _selectedVisual;
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField, Range(0f, 1f)] private float _unavailableAlpha = 0.3f;
        
        public void SetView(Data data)
        {
            _name.text = data.Name;
            _price.SetView(data.Price);
            _icon.sprite = data.Icon;
            _icon.enabled = data.Icon != null;
            _rarity.color = data.RarityColor;
            _rarityGlow.color = new Color(data.RarityColor.r, data.RarityColor.g, data.RarityColor.b, _rarityGlowAlpha);
            _statTrakBadge.SetActive(data.IsStatTrak);
            _souvenirBadge.SetActive(data.IsSouvenir);

            Price = data.Price;
        }

        public void SetState(SkinCardState state)
        {
            var isUnavailable = state == SkinCardState.Unavailable;

            _selectedVisual.SetActive(state == SkinCardState.Selected);
            _canvasGroup.alpha = isUnavailable == true ? _unavailableAlpha : 1f;
            _canvasGroup.interactable = isUnavailable == false;
            _canvasGroup.blocksRaycasts = isUnavailable == false;
        }

        private void OnEnable()
        {
            if (_button != null)
            {
                _button.onClick.AddListener(ClickHandle);
            }
        }

        private void ClickHandle()
        {
            Clicked?.Invoke(this);
        }

        private void OnDisable()
        {
            if (_button != null)
            {
                _button.onClick.RemoveListener(ClickHandle);
            }
        }

        public struct Data
        {
            public string Name;
            public Sprite Icon;
            public Color RarityColor;
            public float Price;
            public bool IsStatTrak;
            public bool IsSouvenir;
        }
    }
}