using System;
using QCore.UISystem.Panels;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Settings.UI.Panels
{
    public class ClearSaveConfirmPopup : Panel
    {
        public event Action ConfirmClickHandle;
        public event Action CancelClickHandle;

        [SerializeField] private Button _confirmButton;
        [SerializeField] private Button _cancelButton;

        private void OnEnable()
        {
            _confirmButton.onClick.AddListener(ConfirmButtonClickHandle);
            _cancelButton.onClick.AddListener(CancelButtonClickHandle);
        }

        private void OnDisable()
        {
            _confirmButton.onClick.RemoveListener(ConfirmButtonClickHandle);
            _cancelButton.onClick.RemoveListener(CancelButtonClickHandle);
        }

        private void ConfirmButtonClickHandle()
        {
            ConfirmClickHandle?.Invoke();
        }

        private void CancelButtonClickHandle()
        {
            CancelClickHandle?.Invoke();
        }
    }
}
