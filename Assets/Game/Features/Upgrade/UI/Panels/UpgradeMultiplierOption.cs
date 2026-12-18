using System;
using System.Globalization;
using Shared.UI.Theme;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Upgrade.UI.Panels
{
    public class UpgradeMultiplierOption : MonoBehaviour
    {
        public event Action<UpgradeMultiplierOption> Clicked;

        [SerializeField] private Button _button;
        [SerializeField] private TMP_Text _label;
        [SerializeField] private string _labelFormat = "x{0:0.##}";
        [SerializeField] private UiTheme _theme;

        private void OnEnable()
        {
            _button.onClick.AddListener(ClickHandle);
        }

        public void SetMultiplier(float multiplier)
        {
            _label.text = string.Format(CultureInfo.InvariantCulture, _labelFormat, multiplier);
        }

        public void SetState(bool isAvailable, bool isSelected)
        {
            _button.interactable = isAvailable;
            _label.color = _theme.GetColor(isSelected == true ? UiColorToken.Background : UiColorToken.TextMuted);
        }

        private void ClickHandle()
        {
            Clicked?.Invoke(this);
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(ClickHandle);
        }
    }
}
