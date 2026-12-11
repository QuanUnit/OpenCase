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
        [SerializeField] private Color _frameHoverColor = new Color32(0xFF, 0x8A, 0x1F, 0xFF);
        
        public void SetData(CaseConfig caseConfig, ContentImageSource iconSource)
        {
            CaseId = caseConfig.Id;
            
            _mainIcon.Bind(iconSource);
            _name.text = caseConfig.Name;
            _price.SetView(caseConfig.Price);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _frame.color = _frameHoverColor;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _frame.color = _frameColor;
        }

        private void OnEnable()
        {
            _frame.color = _frameColor;
            _openButton.onClick.AddListener(OpenClickHandle);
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