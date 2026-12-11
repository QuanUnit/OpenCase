using System;
using System.Collections.Generic;
using QCore.UISystem.Panels;
using Features.SlotMachine.UI;
using Features.Skins.Data;
using Shared.UI;
using Shared.UI.Effects;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Cases.UI.Panels
{
    public class CaseSpinSubPanel : Panel
    {
        public event Action SpinClicked;
        public event Action BackClicked;
        public event Action<int> CountSelected;

        [Header("Slot machines")]
        [SerializeField] private SlotMachineCellView _slotMachineCellPrefab;
        [SerializeField] private RectTransform _slotMachinesStack;
        [SerializeField, Range(0f, 1f)] private float _multipleSpinsScale = 0.6f;

        [Header("Count selector")]
        [SerializeField] private SpinCountOptionView _countOptionPrefab;
        [SerializeField] private RectTransform _countOptionsContainer;

        [Header("Spin button")]
        [SerializeField] private Button _spinButton;
        [SerializeField] private TextedCurrencyView _spinPrice;
        [SerializeField] private Behaviour _spinButtonShine;

        [Header("Header")]
        [SerializeField] private Button _backButton;
        [SerializeField] private TMP_Text _caseName;
        [SerializeField] private RectTransform _idleHint;

        [Header("Case contents")]
        [SerializeField] private CaseContentItemView _caseContentItemPrefab;
        [SerializeField] private RectTransform _caseContentsGrid;
        [SerializeField] private TMP_Text _caseContentsCountText;
        [SerializeField] private string _caseContentsCountFormat = "{0} ITEMS";
        [SerializeField] private ScrollRect _scrollRect;

        private readonly List<LayoutElement> _slotMachineCells = new List<LayoutElement>();
        private readonly List<HorizontalSlotMachine> _slotMachines = new List<HorizontalSlotMachine>();
        private readonly List<HorizontalSlotMachine> _activeSlotMachines = new List<HorizontalSlotMachine>();
        private readonly List<CaseContentItemView> _caseContentItems = new List<CaseContentItemView>();
        private readonly List<SpinCountOptionView> _countOptions = new List<SpinCountOptionView>();

        private bool _isSpinning;
        private bool _isAffordable = true;

        private void OnEnable()
        {
            _spinButton.onClick.AddListener(SpinClickHandle);
            _backButton.onClick.AddListener(BackClickHandle);
            _idleHint.gameObject.SetActive(true);
        }

        public void SetCaseView(string caseName)
        {
            _caseName.text = caseName;
        }

        public void SetSpinPrice(float price)
        {
            _spinPrice.SetView(price);
        }

        public void SetCaseContents(IReadOnlyList<SkinCardData> items)
        {
            while (_caseContentItems.Count < items.Count)
            {
                _caseContentItems.Add(Instantiate(_caseContentItemPrefab, _caseContentsGrid));
            }

            for (var index = 0; index < _caseContentItems.Count; index++)
            {
                var item = _caseContentItems[index];
                var isActive = index < items.Count;

                item.gameObject.SetActive(isActive);

                if (isActive == true)
                {
                    item.SetView(items[index]);
                }
            }

            _caseContentsCountText.text = string.Format(_caseContentsCountFormat, items.Count);
            _scrollRect.verticalNormalizedPosition = 1f;
        }

        public void SetCountOptions(int minCount, int maxCount)
        {
            var optionsCount = maxCount - minCount + 1;

            if (_countOptions.Count == optionsCount && _countOptions[0].Count == minCount)
            {
                return;
            }

            foreach (var countOption in _countOptions)
            {
                countOption.Clicked -= CountOptionClickHandle;
                Destroy(countOption.gameObject);
            }

            _countOptions.Clear();

            for (var count = minCount; count <= maxCount; count++)
            {
                var countOption = Instantiate(_countOptionPrefab, _countOptionsContainer);
                countOption.SetCount(count);
                countOption.Clicked += CountOptionClickHandle;

                _countOptions.Add(countOption);
            }

            RefreshCountOptionsInteractable();
        }

        public void SetSelectedCount(int count)
        {
            foreach (var countOption in _countOptions)
            {
                countOption.SetSelected(countOption.Count == count);
            }
        }

        public IReadOnlyList<HorizontalSlotMachine> PrepareSlotMachines(int count)
        {
            while (_slotMachines.Count < count)
            {
                CreateSlotMachine();
            }

            _activeSlotMachines.Clear();

            var scale = count == 1 ? 1f : _multipleSpinsScale;
            var cellHeight = _slotMachineCellPrefab.DesignHeight * scale;

            for (var index = 0; index < _slotMachines.Count; index++)
            {
                var slotMachine = _slotMachines[index];
                var cell = _slotMachineCells[index];
                var isActive = index < count;

                slotMachine.StopSpinAndClear();

                cell.minHeight = cellHeight;
                cell.preferredHeight = cellHeight;
                cell.gameObject.SetActive(isActive);

                if (isActive == true)
                {
                    _activeSlotMachines.Add(slotMachine);
                }
            }

            _idleHint.gameObject.SetActive(true);

            return _activeSlotMachines;
        }

        public void PrewarmSlotMachines(int count)
        {
            while (_slotMachines.Count < count)
            {
                CreateSlotMachine();
            }

            for (var index = 0; index < count; index++)
            {
                _slotMachines[index].Prewarm();
            }
        }

        public void StopSlotMachines()
        {
            foreach (var slotMachine in _slotMachines)
            {
                slotMachine.StopSpinAndClear();
            }
        }

        public void SetSpinState(bool isSpinning)
        {
            _isSpinning = isSpinning;

            RefreshCountOptionsInteractable();
            RefreshSpinButtonInteractable();
        }

        public void SetSpinAffordable(bool isAffordable)
        {
            _isAffordable = isAffordable;

            _spinButtonShine.enabled = isAffordable;

            RefreshSpinButtonInteractable();
        }

        public void HideIdleHint()
        {
            _idleHint.gameObject.SetActive(false);
        }

        private void CreateSlotMachine()
        {
            var cell = Instantiate(_slotMachineCellPrefab, _slotMachinesStack);
            var slotMachine = cell.SlotMachine;

            cell.name = $"{_slotMachineCellPrefab.name} ({_slotMachines.Count})";

            _slotMachineCells.Add(cell.LayoutElement);
            _slotMachines.Add(slotMachine);
            _idleHint.SetAsLastSibling();
        }

        private void RefreshCountOptionsInteractable()
        {
            foreach (var countOption in _countOptions)
            {
                countOption.SetInteractable(_isSpinning == false);
            }
        }

        private void RefreshSpinButtonInteractable()
        {
            _spinButton.interactable = _isSpinning == false && _isAffordable == true;
        }

        private void CountOptionClickHandle(int count)
        {
            CountSelected?.Invoke(count);
        }

        private void BackClickHandle()
        {
            BackClicked?.Invoke();
        }

        private void SpinClickHandle()
        {
            SpinClicked?.Invoke();
        }

        private void OnDisable()
        {
            _spinButton.onClick.RemoveListener(SpinClickHandle);
            _backButton.onClick.RemoveListener(BackClickHandle);
        }

        private void OnDestroy()
        {
            foreach (var countOption in _countOptions)
            {
                countOption.Clicked -= CountOptionClickHandle;
            }
        }
    }
}
