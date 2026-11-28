using System;
using QCore.UISystem.Panels;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Settings.UI.Panels
{
    public class SettingsPanel : Panel
    {
        public event Action ClearSaveClickHandle;
        public event Action CloseClickHandle;

        [SerializeField] private Button _clearSaveButton;
        [SerializeField] private Button _closeButton;
        [SerializeField] private ClearSaveConfirmPopup _clearSaveConfirmPopup;

        public ClearSaveConfirmPopup ClearSaveConfirmPopup => _clearSaveConfirmPopup;

        private void OnEnable()
        {
            _clearSaveButton.onClick.AddListener(ClearSaveButtonClickHandle);
            _closeButton.onClick.AddListener(CloseButtonClickHandle);
        }

        private void OnDisable()
        {
            _clearSaveButton.onClick.RemoveListener(ClearSaveButtonClickHandle);
            _closeButton.onClick.RemoveListener(CloseButtonClickHandle);
        }

        private void ClearSaveButtonClickHandle()
        {
            ClearSaveClickHandle?.Invoke();
        }

        private void CloseButtonClickHandle()
        {
            CloseClickHandle?.Invoke();
        }
    }
}
