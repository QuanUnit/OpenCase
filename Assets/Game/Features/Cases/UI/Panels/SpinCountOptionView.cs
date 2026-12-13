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
            _text.color = _theme.GetColor(_isSelected == true ? UiColorToken.Background : UiColorToken.TextMuted);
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
