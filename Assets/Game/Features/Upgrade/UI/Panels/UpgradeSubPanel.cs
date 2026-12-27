using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Features.Inventory.UI.Panels;
using Features.Skins.Data;
using QCore.UISystem.Panels;
using Shared.UI.Effects;
using Shared.UI.Layout.Orientation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Upgrade.UI.Panels
{
    public class UpgradeSubPanel : Panel, IOrientationRefreshable
    {
        public event Action<int> MultiplierClicked;
        public event Action UpgradeClicked;
        public event Action<int> TargetClicked;
        public event Action RefreshTargetsClicked;
        public event Action<float> ExtraChanged;

        public SkinPicker SkinPicker => _skinPicker;

        [Header("Inventory")]
        [SerializeField] private SkinPicker _skinPicker;

        [Header("Upgrade")]
        [SerializeField] private UpgradeSkinCard _sourceCard;
        [SerializeField] private UpgradeSourceStack _sourceStack;
        [SerializeField] private UpgradeSkinCard _targetCard;
        [SerializeField] private UpgradeChanceDial _chanceDial;
        [SerializeField] private Transform _multipliersRoot;
        [SerializeField] private SelectionKnob _multiplierKnob;
        [SerializeField] private UpgradeMultiplierOption _multiplierOptionPrefab;
        [SerializeField] private Button _upgradeButton;
        [SerializeField] private CanvasGroup _inputGroup;

        [Header("Targets")]
        [SerializeField] private ScrollRect _targetsScroll;
        [SerializeField] private Transform _targetsRoot;
        [SerializeField] private UpgradeTargetOption _targetOptionPrefab;
        [SerializeField] private GameObject _targetsEmptyState;
        [SerializeField] private Button _refreshTargetsButton;

        [Header("Extra")]
        [SerializeField] private UpgradeExtraMoneyInput _extraInput;

        [Header("Result")]
        [SerializeField] private TMP_Text _resultText;
        [SerializeField] private string _failText = "LOST";
        [SerializeField] private Color _failColor;
        [SerializeField, Range(0f, 0.3f)] private float _lostFlashAlpha = 0.12f;
        [SerializeField] private ScreenFlash _screenFlash;

        [Header("Portrait")]
        [SerializeField] private PickerPortraitScroll _portraitScroll;
        [SerializeField] private UpgradeButtonCaption _upgradeCaption;

        private Sequence _lostFadeSequence;
        private bool _isPortrait;

        private readonly List<UpgradeMultiplierOption> _multiplierOptions = new List<UpgradeMultiplierOption>();
        private readonly List<UpgradeTargetOption> _targetOptions = new List<UpgradeTargetOption>();

        private void OnEnable()
        {
            var orientationRoot = GetComponentInParent<OrientationRoot>(true);

            if (orientationRoot != null)
            {
                _isPortrait = orientationRoot.Current == LayoutOrientation.Portrait;
                RefreshTargetsRow();
            }

            _sourceCard.EmptyClicked += SourceEmptyClickHandle;
            _upgradeButton.onClick.AddListener(UpgradeButtonClickHandle);
            _refreshTargetsButton.onClick.AddListener(RefreshTargetsButtonClickHandle);
            _extraInput.ValueChanged += ExtraValueChangeHandle;
            _resultText.gameObject.SetActive(false);
        }

        public void SetMultipliers(IReadOnlyList<float> multipliers)
        {
            RemoveMultiplierOptions();

            foreach (var multiplier in multipliers)
            {
                var option = Instantiate(_multiplierOptionPrefab, _multipliersRoot);
                option.SetMultiplier(multiplier);
                option.Clicked += MultiplierOptionClickHandle;

                _multiplierOptions.Add(option);
            }
        }

        public void SetMultiplierStates(IReadOnlyList<bool> availability, int selectedIndex)
        {
            for (var index = 0; index < _multiplierOptions.Count; index++)
            {
                _multiplierOptions[index].SetState(availability[index], index == selectedIndex);
            }

            RectTransform selected = null;

            if (selectedIndex >= 0 && selectedIndex < _multiplierOptions.Count)
            {
                selected = (RectTransform)_multiplierOptions[selectedIndex].transform;
            }

            _multiplierKnob.Select(selected);
        }

        public void SetTargets(IReadOnlyList<SkinCardData> targets)
        {
            RemoveTargetOptions();

            foreach (var target in targets)
            {
                var option = Instantiate(_targetOptionPrefab, _targetsRoot);
                option.SetView(target);
                option.SetSelected(false);
                option.Clicked += TargetOptionClickHandle;

                _targetOptions.Add(option);
            }

            _targetsEmptyState.SetActive(_targetOptions.Count == 0);
            RefreshTargetsRow();
            _targetsScroll.horizontalNormalizedPosition = 0f;
        }

        public void SetTargetsEmpty()
        {
            RemoveTargetOptions();

            _targetsEmptyState.SetActive(true);
            RefreshTargetsRow();
        }

        public void SetSelectedTarget(int index)
        {
            for (var optionIndex = 0; optionIndex < _targetOptions.Count; optionIndex++)
            {
                _targetOptions[optionIndex].SetSelected(optionIndex == index);
            }
        }

        public void SetRefreshInteractable(bool isInteractable)
        {
            _refreshTargetsButton.interactable = isInteractable;
        }

        public void SetExtraRange(float max)
        {
            _extraInput.SetRange(max);
        }

        public void SetExtra(float value)
        {
            _extraInput.SetValue(value);
        }

        public void SetSource(SkinCardData data, int count)
        {
            _sourceCard.SetData(data);
            _sourceStack.SetCount(count);
        }

        public void SetSourceEmpty()
        {
            _sourceCard.SetEmpty();
            _sourceStack.SetCount(0);
        }

        public void SetTarget(SkinCardData data, float chance)
        {
            _targetCard.SetData(data);
            _chanceDial.SetChance(chance);
            _upgradeCaption.SetChance(_chanceDial.ChanceText);
        }

        public void SetTargetEmpty()
        {
            _targetCard.SetEmpty();
            _chanceDial.SetEmpty();
            _upgradeCaption.SetEmpty();
        }

        public void SetUpgradeInteractable(bool isInteractable)
        {
            _upgradeButton.interactable = isInteractable;
        }

        public void SetInputBlocked(bool isBlocked)
        {
            _inputGroup.interactable = isBlocked == false;
            _inputGroup.blocksRaycasts = isBlocked == false;

            if (isBlocked == true)
            {
                SkinPicker.CloseDropdowns();
            }
        }

        public void ScrollToTop()
        {
            _portraitScroll.ScrollToTop();
        }

        public void RefreshLayout(LayoutOrientation orientation, bool isOrientationChanged)
        {
            _isPortrait = orientation == LayoutOrientation.Portrait;

            RefreshTargetsRow();
        }

        public void ResetResult()
        {
            _lostFadeSequence?.Kill();
            _lostFadeSequence = null;

            _sourceCard.ResetState();
            _targetCard.ResetState();
            SetResultAlpha(1f);
            _screenFlash.Stop();
            _resultText.gameObject.SetActive(false);
            _chanceDial.SetChanceTextVisible(true);
            _chanceDial.SetResultMode(false);
            _chanceDial.ResetPointer();
        }

        public UniTask PlayRoll(float chance, bool isSuccess, int turns, float duration, CancellationToken cancellationToken)
        {
            ResetResult();

            return _chanceDial.PlayRoll(chance, isSuccess, turns, duration, cancellationToken);
        }

        public void PlayResult(bool isSuccess, SkinCardData target)
        {
            if (isSuccess == true)
            {
                _targetCard.PlayWin();
                _screenFlash.Play(target.RarityVisual.RarityMainColor);
                return;
            }

            _chanceDial.SetChanceTextVisible(false);
            _chanceDial.SetResultMode(true);
            _resultText.gameObject.SetActive(true);
            _resultText.text = _failText;
            _resultText.color = _failColor;
            _sourceCard.PlayLost();
            _targetCard.PlayDimmed();
            _screenFlash.Play(_failColor, _lostFlashAlpha);
        }

        public async UniTask PlayLostFadeOut(float duration, CancellationToken cancellationToken)
        {
            _lostFadeSequence?.Kill();

            _lostFadeSequence = DOTween.Sequence()
                .Append(DOTween.To(GetResultAlpha, SetResultAlpha, 0f, duration))
                .Join(_sourceCard.CreateFadeOut(duration))
                .Join(_targetCard.CreateFadeOut(duration))
                .SetUpdate(true)
                .SetLink(gameObject);

            await _lostFadeSequence.ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, cancellationToken);
        }

        private void RefreshTargetsRow()
        {
            var isRefreshShown = _isPortrait == false || _targetOptions.Count > 0;

            _refreshTargetsButton.gameObject.SetActive(isRefreshShown);

            if (_refreshTargetsButton.transform.parent == _targetsRoot)
            {
                _refreshTargetsButton.transform.SetAsLastSibling();
            }
        }

        private float GetResultAlpha()
        {
            return _resultText.color.a;
        }

        private void SetResultAlpha(float alpha)
        {
            var color = _resultText.color;
            color.a = alpha;
            _resultText.color = color;
        }

        private void RemoveMultiplierOptions()
        {
            foreach (var option in _multiplierOptions)
            {
                option.Clicked -= MultiplierOptionClickHandle;
                Destroy(option.gameObject);
            }

            _multiplierOptions.Clear();
        }

        private void RemoveTargetOptions()
        {
            foreach (var option in _targetOptions)
            {
                option.Clicked -= TargetOptionClickHandle;
                option.gameObject.SetActive(false);
                Destroy(option.gameObject);
            }

            _targetOptions.Clear();
        }

        private void TargetOptionClickHandle(UpgradeTargetOption sender)
        {
            TargetClicked?.Invoke(_targetOptions.IndexOf(sender));
        }

        private void RefreshTargetsButtonClickHandle()
        {
            RefreshTargetsClicked?.Invoke();
        }

        private void ExtraValueChangeHandle(float value)
        {
            ExtraChanged?.Invoke(value);
        }

        private void MultiplierOptionClickHandle(UpgradeMultiplierOption sender)
        {
            MultiplierClicked?.Invoke(_multiplierOptions.IndexOf(sender));
        }

        private void SourceEmptyClickHandle()
        {
            _portraitScroll.ScrollToPicker();
        }

        private void UpgradeButtonClickHandle()
        {
            UpgradeClicked?.Invoke();
        }

        private void OnDisable()
        {
            _sourceCard.EmptyClicked -= SourceEmptyClickHandle;
            _upgradeButton.onClick.RemoveListener(UpgradeButtonClickHandle);
            _refreshTargetsButton.onClick.RemoveListener(RefreshTargetsButtonClickHandle);
            _extraInput.ValueChanged -= ExtraValueChangeHandle;
        }
    }
}
