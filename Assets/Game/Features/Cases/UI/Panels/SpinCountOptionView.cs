using System;
using Shared.UI.Theme;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Cases.UI.Panels
{
    public class SpinCountOptionView : MonoBehaviour
    {
        public event Action<int> Clicked;

        public int Count { get; private set; }

        [SerializeField] private Button _button;
        [SerializeField] private Image _visual;
        [SerializeField] private TMP_Text _text;
        [SerializeField] private string _textFormat = "x{0}";
        [SerializeField] private UiTheme _theme;

        private bool _isSelected;

        private void OnEnable()
        {
            _button.onClick.AddListener(ClickHandle);
        }

        public void SetCount(int count)
        {
            Count = count;
            _text.text = string.Format(_textFormat, count);
        }

        public void SetSelected(bool isSelected)
        {
            _isSelected = isSelected;

            Refresh();
        }

        public void SetInteractable(bool isInteractable)
        {
            _button.interactable = isInteractable;

            Refresh();
        }

        private void Refresh()
        {
            var fillColor = _theme.GetColor(_isSelected == true ? UiColorToken.Accent : UiColorToken.SurfaceRaised);
            var textColor = _theme.GetColor(_isSelected == true ? UiColorToken.Background : UiColorToken.TextMuted);

            _visual.color = fillColor;
            _text.color = textColor;
        }

        private void ClickHandle()
        {
            Clicked?.Invoke(Count);
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(ClickHandle);
        }
    }
}
