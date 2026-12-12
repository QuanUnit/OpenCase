using System;
using Shared.ContentLoading;
using Shared.UI;
using Features.Cases.Data;
using Features.Cases.Configs;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Features.Cases.UI.Panels
{
    public class CaseView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        public event Action<CaseView> OpenClicked;
        
        public CaseId CaseId { get; private set; }
        
        [SerializeField] private Button _openButton;
        [SerializeField] private AsyncImage _mainIcon;
        [SerializeField] private TMP_Text _name;
        [SerializeField] private TextedCurrencyView _price;
        [SerializeField] private Image _frame;
        [SerializeField] private Color _frameColor = new Color32(0x2A, 0x2F, 0x3D, 0xFF);
        [SerializeField, Range(0f, 1f)] private float _frameHoverAlpha = 0.7f;
        [SerializeField] private Color _fallbackAccentColor = new Color32(0xBE, 0xC8, 0xD7, 0xFF);
        [SerializeField] private Image _bottomGlow;
        [SerializeField, Range(0f, 1f)] private float _bottomGlowAlpha = 0.05f;
        [SerializeField, Range(0f, 1f)] private float _bottomGlowHoverAlpha = 0.11f;
        [SerializeField] private Image _pedestal;
        [SerializeField, Range(0f, 1f)] private float _pedestalAlpha = 0.9f;
        [SerializeField] private Image _pedestalHalo;
        [SerializeField, Range(0f, 1f)] private float _pedestalHaloAlpha = 0.15f;

        private Color _accentColor;
        private bool _hasData;
        
        public void SetData(CaseConfig caseConfig, ContentImageSource iconSource)
        {
            CaseId = caseConfig.Id;
            _accentColor = CaseAccentColors.Resolve(caseConfig.ContextData.AccentColor, _fallbackAccentColor);
            _hasData = true;
            
            _mainIcon.Bind(iconSource);
            _name.text = caseConfig.Name;
            _price.SetView(caseConfig.Price);

            _pedestal.color = WithAlpha(_accentColor, _pedestalAlpha);
            _pedestalHalo.color = WithAlpha(_accentColor, _pedestalHaloAlpha);
            ApplyHover(false);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            ApplyHover(true);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            ApplyHover(false);
        }

        private void OnEnable()
        {
            ApplyHover(false);
            _openButton.onClick.AddListener(OpenClickHandle);
        }

        private void ApplyHover(bool isHovered)
        {
            if (_hasData == false)
            {
                _frame.color = _frameColor;
                return;
            }

            if (isHovered == true)
            {
                _frame.color = WithAlpha(_accentColor, _frameHoverAlpha);
                _bottomGlow.color = WithAlpha(_accentColor, _bottomGlowHoverAlpha);
                return;
            }

            _frame.color = _frameColor;
            _bottomGlow.color = WithAlpha(_accentColor, _bottomGlowAlpha);
        }

        private Color WithAlpha(Color color, float alpha)
        {
            color.a = alpha;
            return color;
        }

        private void OpenClickHandle()
        {
            OpenClicked?.Invoke(this);
        }

        private void OnDisable()
        {
            _openButton.onClick.RemoveListener(OpenClickHandle);
        }
    }
}