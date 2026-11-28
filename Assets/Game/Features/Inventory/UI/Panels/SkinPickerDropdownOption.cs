using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Inventory.UI.Panels
{
    public class SkinPickerDropdownOption : MonoBehaviour
    {
        public event Action<SkinPickerDropdownOption> Clicked;

        [SerializeField] private Button _button;
        [SerializeField] private TMP_Text _label;
        [SerializeField] private Image _dot;
        [SerializeField] private GameObject _check;
        [SerializeField] private Color _normalLabelColor;
        [SerializeField] private Color _checkedLabelColor;

        private void OnEnable()
        {
            _button.onClick.AddListener(ClickHandle);
        }

        public void SetView(Data data)
        {
            _label.text = data.Label;
            _label.color = data.IsChecked == true ? _checkedLabelColor : _normalLabelColor;
            _dot.gameObject.SetActive(data.HasDot);
            _dot.color = data.DotColor;
            _check.SetActive(data.IsChecked);
        }

        private void ClickHandle()
        {
            Clicked?.Invoke(this);
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(ClickHandle);
        }

        public struct Data
        {
            public string Label;
            public bool HasDot;
            public Color DotColor;
            public bool IsChecked;
        }
    }
}
