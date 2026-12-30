using System;
using Features.Cases.Configs;
using Features.Cases.Data;
using Shared.ContentLoading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Cases.UI.Panels
{
    public class FreeCaseView : MonoBehaviour
    {
        public event Action<FreeCaseView> OpenClicked;

        public CaseId CaseId { get; private set; }

        [SerializeField] private Button _openButton;
        [SerializeField] private AsyncImage _icon;
        [SerializeField] private TMP_Text _name;
        [SerializeField] private TMP_Text _count;

        private void OnEnable()
        {
            _openButton.onClick.AddListener(OpenClickHandle);
        }

        public void SetData(CaseConfig caseConfig, int count, ContentImageSource iconSource)
        {
            CaseId = caseConfig.Id;

            _icon.Bind(iconSource);
            _name.text = caseConfig.Name;
            _count.text = FreeOpeningsFormatter.Format(count);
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
