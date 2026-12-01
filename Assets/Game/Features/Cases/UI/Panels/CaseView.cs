using System;
using Shared.ContentLoading;
using Shared.UI;
using Features.Cases.Data;
using Features.Cases.Configs;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Cases.UI.Panels
{
    public class CaseView : MonoBehaviour
    {
        public event Action<CaseView> OpenClicked;
        
        public CaseId CaseId { get; private set; }
        
        [SerializeField] private Button _openButton;
        [SerializeField] private AsyncImage _mainIcon;
        [SerializeField] private TMP_Text _name;
        [SerializeField] private TextedCurrencyView _price;
        
        public void SetData(CaseConfig caseConfig, ContentImageSource iconSource)
        {
            CaseId = caseConfig.Id;
            
            _mainIcon.Bind(iconSource);
            _name.text = caseConfig.Name;
            _price.SetView(caseConfig.Price);
        }

        private void OnEnable()
        {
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