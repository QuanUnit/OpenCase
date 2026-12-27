using System;
using System.Collections.Generic;
using Shared.Tools.UI;
using Shared.UI.Layout.Orientation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Inventory.UI.Panels
{
    [DefaultExecutionOrder(100)]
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
        [SerializeField] private RectTransform _list;
        [SerializeField] private Transform _optionsRoot;
        [SerializeField] private SkinPickerDropdownOption _optionPrefab;
        [SerializeField] private bool _isClosingOnSelect;
        [SerializeField] private Vector2 _screenEdgeMargin = new Vector2(8f, 24f);

        private readonly List<SkinPickerDropdownOption> _options = new List<SkinPickerDropdownOption>();

        private readonly Vector3[] _corners = new Vector3[4];

        private Vector2 _authoredListPosition;
        private bool _isPlacementPending;

        private void Awake()
        {
            _authoredListPosition = _list.anchoredPosition;
        }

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

        public void Reposition()
        {
            if (_popup.activeSelf == false)
            {
                return;
            }

            PlaceList();
            _isPlacementPending = true;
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
                PlaceList();
            }

            _background.color = isOpened == true ? _openedBackgroundColor : _closedBackgroundColor;
        }

        private void LateUpdate()
        {
            if (_isPlacementPending == false)
            {
                return;
            }

            _isPlacementPending = false;

            if (_popup.activeSelf == true)
            {
                PlaceList();
            }
        }

        private void PlaceList()
        {
            var buttonScale = transform.localScale;
            transform.localScale = Vector3.one;
            _list.anchoredPosition = _authoredListPosition;
            LayoutRebuilder.ForceRebuildLayoutImmediate(_list);

            var root = (RectTransform)_popupCanvas.rootCanvas.transform;
            var offset = DropdownPlacementMath.GetOffset(
                GetRect(_list, root),
                GetRect((RectTransform)transform, root),
                GetVisibleArea(root));

            if (offset != Vector2.zero)
            {
                _list.position += root.TransformVector(offset);
            }

            transform.localScale = buttonScale;
        }

        private Rect GetRect(RectTransform target, RectTransform space)
        {
            target.GetWorldCorners(_corners);

            var minimum = space.InverseTransformPoint(_corners[0]);
            var maximum = space.InverseTransformPoint(_corners[2]);

            return Rect.MinMaxRect(minimum.x, minimum.y, maximum.x, maximum.y);
        }

        private Rect GetVisibleArea(RectTransform root)
        {
            var area = root.rect;
            var orientationRoot = GetComponentInParent<OrientationRoot>();

            if (orientationRoot != null && orientationRoot.Current == LayoutOrientation.Portrait)
            {
                var safeArea = SafeAreaMath.GetNormalized(Screen.safeArea, new Vector2(Screen.width, Screen.height));

                area = Rect.MinMaxRect(
                    area.xMin + area.width * safeArea.xMin,
                    area.yMin + area.height * safeArea.yMin,
                    area.xMin + area.width * safeArea.xMax,
                    area.yMin + area.height * safeArea.yMax);
            }

            return Rect.MinMaxRect(
                area.xMin + _screenEdgeMargin.x,
                area.yMin + _screenEdgeMargin.y,
                area.xMax - _screenEdgeMargin.x,
                area.yMax - _screenEdgeMargin.y);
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
