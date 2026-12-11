using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Inventory.UI.Panels
{
    public class SkinPickerDropdown : MonoBehaviour
    {
        public event Action<int> OptionClicked;

        [SerializeField] private Button _button;
        [SerializeField] private TMP_Text _label;
        [SerializeField] private Image _background;
        [SerializeField] private Color _closedBackgroundColor;
        [SerializeField] private Color _openedBackgroundColor;
        [SerializeField] private GameObject _popup;
        [SerializeField] private Canvas _popupCanvas;
        [SerializeField] private int _popupSortingOrder = 100;
        [SerializeField] private Button _blocker;
        [SerializeField] private Transform _optionsRoot;
        [SerializeField] private SkinPickerDropdownOption _optionPrefab;
        [SerializeField] private bool _isClosingOnSelect;

        private readonly List<SkinPickerDropdownOption> _options = new List<SkinPickerDropdownOption>();

        private void OnEnable()
        {
            _button.onClick.AddListener(ButtonClickHandle);
            _blocker.onClick.AddListener(BlockerClickHandle);

            SetOpened(false);
        }

        public void SetLabel(string label)
        {
            _label.text = label;
        }

        public void SetOptions(IReadOnlyList<SkinPickerDropdownOption.Data> options)
        {
            while (_options.Count < options.Count)
            {
                var created = Instantiate(_optionPrefab, _optionsRoot);
                created.Clicked += OptionClickHandle;
                _options.Add(created);
            }

            for (var index = 0; index < _options.Count; index++)
            {
                var isUsed = index < options.Count;

                _options[index].gameObject.SetActive(isUsed);

                if (isUsed == true)
                {
                    _options[index].SetView(options[index]);
                }
            }
        }

        public void Close()
        {
            SetOpened(false);
        }

        private void SetOpened(bool isOpened)
        {
            _popup.SetActive(isOpened);

            if (isOpened == true)
            {
                _popupCanvas.overrideSorting = true;
                _popupCanvas.sortingOrder = _popupSortingOrder;
            }

            _background.color = isOpened == true ? _openedBackgroundColor : _closedBackgroundColor;
        }

        private void ButtonClickHandle()
        {
            SetOpened(_popup.activeSelf == false);
        }

        private void BlockerClickHandle()
        {
            SetOpened(false);
        }

        private void OptionClickHandle(SkinPickerDropdownOption sender)
        {
            if (_isClosingOnSelect == true)
            {
                SetOpened(false);
            }

            OptionClicked?.Invoke(_options.IndexOf(sender));
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(ButtonClickHandle);
            _blocker.onClick.RemoveListener(BlockerClickHandle);

            SetOpened(false);
        }
    }
}
