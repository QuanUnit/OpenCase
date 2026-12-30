using System;
using System.Collections.Generic;
using DG.Tweening;
using Features.Cases.Configs;
using Features.Cases.Data;
using QCore.UISystem.Panels;
using Features.SlotMachine.Data;
using Features.SlotMachine.UI;
using Features.Skins.Data;
using Shared.ContentLoading;
using Shared.Economy;
using Shared.Tools.Colors;
using Shared.Tools.UI;
using Shared.UI;
using Shared.UI.Effects;
using Shared.UI.Layout.Orientation;
using Shared.UI.Theme;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Cases.UI.Panels
{
    public class CaseSpinSubPanel : Panel, IOrientationRefreshable
    {
        public event Action SpinClicked;
        public event Action BackClicked;
        public event Action<int> CountSelected;
        public event Action SellAllClicked;
        public event Action<bool> LayoutRefreshed;

        [Header("Slot machines")]
        [SerializeField] private SlotMachineCellView _slotMachineCellPrefab;
        [SerializeField] private RectTransform _slotMachinesStack;
        [SerializeField] private CanvasGroup _slotMachinesGroup;
        [SerializeField, Min(0f)] private float _portraitReelsBottomGap = 13f;

        [Header("Count selector")]
        [SerializeField] private SpinCountOptionView _countOptionPrefab;
        [SerializeField] private RectTransform _countOptionsContainer;
        [SerializeField] private CanvasGroup _countSelectorGroup;
        [SerializeField, Range(0f, 1f)] private float _countSelectorDisabledAlpha = 0.4f;
        [SerializeField] private SelectionKnob _countKnob;

        [Header("Spin button")]
        [SerializeField] private Button _spinButton;
        [SerializeField] private TextedCurrencyView _spinPrice;
        [SerializeField] private GameObject _spinPriceSeparator;
        [SerializeField] private TMP_Text _spinLabel;
        [SerializeField] private string _spinText = "OPEN";
        [SerializeField] private string _spinFreeText = "OPEN FREE";
        [SerializeField] private Behaviour _spinButtonShine;

        [Header("Sell all")]
        [SerializeField] private Button _sellAllButton;
        [SerializeField] private TMP_Text _sellAllLabel;
        [SerializeField] private ButtonFeedback _sellAllFeedback;
        [SerializeField] private CanvasGroup _sellAllInputGroup;
        [SerializeField] private string _sellAllFormat = "SELL ALL +{0}";
        [SerializeField] private string _soldAllFormat = "SOLD ALL +{0}";

        [Header("Actions bar")]
        [SerializeField] private RectTransform _actionsBar;

        [Header("Header")]
        [SerializeField] private Button _backButton;
        [SerializeField] private TMP_Text _caseName;
        [SerializeField] private TMP_Text _caseItemsCountText;
        [SerializeField] private string _caseItemsCountFormat = "{0} ITEMS";
        [SerializeField] private string _caseItemsAndFreeOpensFormat = "{0} · {1}";
        [SerializeField] private AsyncImage _caseIcon;
        [SerializeField] private ScalePunch _caseIconPunch;
        [SerializeField] private Image _caseHalo;
        [SerializeField, Range(0f, 1f)] private float _caseHaloAlpha = 0.44f;
        [SerializeField] private Image _casePedestal;
        [SerializeField, Range(0f, 1f)] private float _casePedestalAlpha = 0.9f;
        [SerializeField] private Color _fallbackAccentColor = new Color32(0xBE, 0xC8, 0xD7, 0xFF);

        [Header("Reveal effects")]
        [SerializeField] private ShockwaveRing _shockwave;
        [SerializeField] private Image _shockwaveImage;
        [SerializeField] private ScreenFlash _screenFlash;

        [Header("Case contents")]
        [SerializeField] private CaseContentItemView _caseContentItemPrefab;
        [SerializeField] private RectTransform _caseContentsGrid;
        [SerializeField] private TMP_Text _caseContentsCountText;
        [SerializeField] private string _caseContentsCountFormat = "{0} ITEMS";
        [SerializeField] private ScrollRect _scrollRect;
        [SerializeField] private RectTransform _scrollContent;

        [Header("Configs")]
        [SerializeField] private CaseSpinConfig _caseSpinConfig;
        [SerializeField] private UiTheme _theme;

        private readonly List<SlotMachineCellView> _slotMachineCells = new List<SlotMachineCellView>();
        private readonly List<HorizontalSlotMachine> _slotMachines = new List<HorizontalSlotMachine>();
        private readonly List<HorizontalSlotMachine> _activeSlotMachines = new List<HorizontalSlotMachine>();
        private readonly List<CaseContentItemView> _caseContentItems = new List<CaseContentItemView>();
        private readonly List<SpinCountOptionView> _countOptions = new List<SpinCountOptionView>();

        private readonly Vector3[] _corners = new Vector3[4];

        private DefineSecondarySlotAction _defineSecondarySlotAction;
        private ConfigureSlotAction _configureSlotAction;
        private Tween _scrollTween;
        private Tween _slotMachinesFadeTween;
        private Color _sellAllLabelColor;
        private bool _isSpinning;
        private bool _isAffordable = true;
        private int _countLimit = int.MaxValue;
        private int _caseItemsCount;
        private bool _isReelsLayoutPending;

        protected override void Awake()
        {
            base.Awake();

            _sellAllLabelColor = _sellAllLabel.color;
        }

        private void OnEnable()
        {
            _spinButton.onClick.AddListener(SpinClickHandle);
            _backButton.onClick.AddListener(BackClickHandle);
            _sellAllButton.onClick.AddListener(SellAllClickHandle);

            _sellAllButton.gameObject.SetActive(false);
        }

        public void SetCaseHeader(string caseName, int itemsCount, ContentImageSource icon, Color accentColor)
        {
            var color = CaseAccentColors.Resolve(accentColor, _fallbackAccentColor);

            _caseName.text = caseName;
            _caseItemsCount = itemsCount;
            _caseIcon.Bind(icon);
            _caseHalo.color = color.WithAlpha(_caseHaloAlpha);
            _casePedestal.color = color.WithAlpha(_casePedestalAlpha);
        }

        public void PlayCaseIconPunch()
        {
            _caseIconPunch.Play();
        }

        public void SetSellAll(bool isVisible, Money amount)
        {
            _sellAllButton.gameObject.SetActive(isVisible);

            if (isVisible == false)
            {
                return;
            }

            ApplySellAllLook(false);
            _sellAllLabel.text = string.Format(_sellAllFormat, NumberCounterFormatter.FormatMoney(amount.ToUnits()));
        }

        public void ShowSellAllSold(Money total)
        {
            _sellAllButton.gameObject.SetActive(true);

            ApplySellAllLook(true);
            _sellAllLabel.text = string.Format(_soldAllFormat, NumberCounterFormatter.FormatMoney(total.ToUnits()));
        }

        public void PlayRevealEffects(Vector3 worldPosition, Color rarityColor)
        {
            _shockwave.transform.position = worldPosition;
            _shockwaveImage.color = rarityColor;
            _shockwave.Play();
            _screenFlash.Play(rarityColor);
        }

        public void ScrollToSlotMachines()
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(_scrollContent);

            var viewportHeight = _scrollRect.viewport.rect.height;
            var scrollRange = _scrollContent.rect.height - viewportHeight;

            if (scrollRange <= 0f)
            {
                return;
            }

            _slotMachinesStack.GetWorldCorners(_corners);

            var stackTop = _scrollContent.InverseTransformPoint(_corners[1]).y;
            var stackBottom = _scrollContent.InverseTransformPoint(_corners[0]).y;
            var blockTop = _scrollContent.rect.yMax - stackTop;
            var blockHeight = stackTop - stackBottom;

            var top = ScrollTargetMath.GetTopToShow(blockTop, blockHeight, viewportHeight, _actionsBar.rect.height, _caseSpinConfig.ScrollMargin);
            var targetPosition = 1f - Mathf.Clamp01(top / scrollRange);

            _scrollTween?.Kill();
            _scrollRect.StopMovement();

            _scrollTween = DOVirtual.Float(_scrollRect.verticalNormalizedPosition, targetPosition, _theme.BaseDuration, ApplyScrollPosition)
                .SetEase(Ease.OutQuad)
                .SetUpdate(true)
                .SetLink(gameObject);
        }

        public void SetSpinPrice(float price)
        {
            _spinPrice.SetView(price);
        }

        public void SetFreeOpens(int freeCount)
        {
            var isFree = freeCount > 0;

            _spinLabel.text = isFree == true ? _spinFreeText : _spinText;
            _spinPriceSeparator.SetActive(isFree == false);
            _spinPrice.gameObject.SetActive(isFree == false);

            var itemsText = string.Format(_caseItemsCountFormat, _caseItemsCount);

            _caseItemsCountText.text = isFree == true ? string.Format(_caseItemsAndFreeOpensFormat, itemsText, FreeOpeningsFormatter.Format(freeCount)) : itemsText;
        }

        public void SetCountLimit(int maxCount)
        {
            _countLimit = maxCount;

            RefreshCountOptionsInteractable();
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
                var isSelected = countOption.Count == count;

                countOption.SetSelected(isSelected);

                if (isSelected == true)
                {
                    _countKnob.Select((RectTransform)countOption.transform);
                }
            }
        }

        public IReadOnlyList<HorizontalSlotMachine> PrepareSlotMachines(int count, DefineSecondarySlotAction defineSecondarySlotAction, ConfigureSlotAction configureSlotAction)
        {
            while (_slotMachines.Count < count)
            {
                CreateSlotMachine();
            }

            var isCountChanged = count != _activeSlotMachines.Count;

            _activeSlotMachines.Clear();

            for (var index = 0; index < _slotMachines.Count; index++)
            {
                var slotMachine = _slotMachines[index];
                var cell = _slotMachineCells[index];
                var isActive = index < count;

                cell.gameObject.SetActive(isActive);

                if (isActive == true)
                {
                    _activeSlotMachines.Add(slotMachine);
                }
                else
                {
                    slotMachine.StopSpinAndClear();
                }
            }

            _defineSecondarySlotAction = defineSecondarySlotAction;
            _configureSlotAction = configureSlotAction;
            _isReelsLayoutPending = gameObject.activeInHierarchy == false;

            if (_isReelsLayoutPending == false)
            {
                LayoutReels(isCountChanged);
            }

            return _activeSlotMachines;
        }

        public void RefreshSlotMachinesSize()
        {
            ApplyCellHeights(_activeSlotMachines.Count);
        }

        public SlotRevealMode GetRevealMode()
        {
            return IsPortrait() == true ? SlotRevealMode.Portrait : SlotRevealMode.Landscape;
        }

        public void RefreshLayout(LayoutOrientation orientation, bool isOrientationChanged)
        {
            if (_isReelsLayoutPending == true)
            {
                return;
            }

            LayoutRefreshed?.Invoke(isOrientationChanged);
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
            _isReelsLayoutPending = false;

            foreach (var slotMachine in _slotMachines)
            {
                slotMachine.StopSpinAndClear();
            }

            ShowSlotMachines();
        }

        public void FadeOutSlotMachines(float duration)
        {
            _slotMachinesFadeTween?.Kill();
            _slotMachinesGroup.blocksRaycasts = false;

            _slotMachinesFadeTween = DOTween.To(() => _slotMachinesGroup.alpha, alpha => _slotMachinesGroup.alpha = alpha, 0f, duration)
                .SetUpdate(true)
                .SetLink(gameObject);
        }

        public void ShowSlotMachines()
        {
            _slotMachinesFadeTween?.Kill();
            _slotMachinesFadeTween = null;

            _slotMachinesGroup.alpha = 1f;
            _slotMachinesGroup.blocksRaycasts = true;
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

        private void CreateSlotMachine()
        {
            var cell = Instantiate(_slotMachineCellPrefab, _slotMachinesStack);
            var slotMachine = cell.SlotMachine;

            cell.name = $"{_slotMachineCellPrefab.name} ({_slotMachines.Count})";

            _slotMachineCells.Add(cell);
            _slotMachines.Add(slotMachine);
        }

        private void LayoutReels(bool isRefillRequired)
        {
            ApplyCellHeights(_activeSlotMachines.Count);

            foreach (var slotMachine in _activeSlotMachines)
            {
                if (isRefillRequired == true || slotMachine.IsIdle == false)
                {
                    slotMachine.FillIdle(_defineSecondarySlotAction, _configureSlotAction);
                }
            }
        }

        private void ApplyCellHeights(int count)
        {
            var designHeight = _slotMachineCellPrefab.DesignHeight;
            var cellHeight = designHeight * _caseSpinConfig.GetSpinScale(count);
            var maxScale = 1f;

            if (IsPortrait() == true)
            {
                cellHeight = GetPortraitCellHeight(count, designHeight);
                maxScale = cellHeight / designHeight;
            }

            foreach (var cell in _slotMachineCells)
            {
                cell.LayoutElement.minHeight = cellHeight;
                cell.LayoutElement.preferredHeight = cellHeight;
                cell.ScaleFitter.SetDesign(designHeight, maxScale);
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate(_scrollContent);
        }

        private bool IsPortrait()
        {
            var orientationRoot = GetComponentInParent<OrientationRoot>(true);

            return orientationRoot != null && orientationRoot.Current == LayoutOrientation.Portrait;
        }

        private float GetPortraitCellHeight(int count, float designHeight)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(_scrollContent);

            _slotMachinesStack.GetWorldCorners(_corners);

            var stackTop = _scrollContent.InverseTransformPoint(_corners[1]).y;
            var headerHeight = _scrollContent.rect.yMax - stackTop;
            var availableHeight = _scrollRect.viewport.rect.height - headerHeight - _actionsBar.rect.height - _portraitReelsBottomGap;
            var spacing = _slotMachinesStack.GetComponent<HorizontalOrVerticalLayoutGroup>().spacing;
            var cellToSlotRatio = designHeight / _slotMachines[0].SlotDesignHeight;

            var slotHeight = ReelHeightMath.GetSlotHeight(count, availableHeight, _caseSpinConfig.GetPortraitSlotHeight(count),
                _caseSpinConfig.PortraitMinSlotHeight, spacing, cellToSlotRatio);

            return slotHeight * cellToSlotRatio;
        }

        private void RefreshCountOptionsInteractable()
        {
            foreach (var countOption in _countOptions)
            {
                countOption.SetLimited(countOption.Count > _countLimit);
                countOption.SetInteractable(_isSpinning == false && countOption.Count <= _countLimit);
            }

            _countSelectorGroup.alpha = _isSpinning == true ? _countSelectorDisabledAlpha : 1f;
        }

        private void RefreshSpinButtonInteractable()
        {
            _spinButton.interactable = _isSpinning == false && _isAffordable == true;
        }

        private void ApplySellAllLook(bool isSold)
        {
            _sellAllButton.interactable = true;

            if (isSold == true)
            {
                _sellAllFeedback.SetColors(_theme.SurfaceRaised, _theme.SurfaceRaised);
                _sellAllInputGroup.blocksRaycasts = false;
                _sellAllLabel.color = _theme.TextMuted;
            }
            else
            {
                _sellAllFeedback.RestoreColors();
                _sellAllInputGroup.blocksRaycasts = true;
                _sellAllLabel.color = _sellAllLabelColor;
            }
        }

        private void ApplyScrollPosition(float position)
        {
            _scrollRect.verticalNormalizedPosition = position;
        }

        private void SellAllClickHandle()
        {
            SellAllClicked?.Invoke();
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

        private void LateUpdate()
        {
            if (_isReelsLayoutPending == false)
            {
                return;
            }

            _isReelsLayoutPending = false;
            LayoutReels(true);
        }

        private void OnDisable()
        {
            _spinButton.onClick.RemoveListener(SpinClickHandle);
            _backButton.onClick.RemoveListener(BackClickHandle);
            _sellAllButton.onClick.RemoveListener(SellAllClickHandle);

            _scrollTween?.Kill();
            _scrollTween = null;

            ShowSlotMachines();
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
