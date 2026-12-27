using System;
using System.Collections.Generic;
using System.Linq;
using Features.Inventory.UI.Panels;
using Features.Skins.Configs;
using Features.Skins.Data;
using Features.Skins.UI.Cards;
using QCore.UISystem.Panels;
using Shared.Tools.Pooling;
using Shared.UI;
using Shared.UI.Effects;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Features.Contracts.UI.Panels
{
    public class ContractSubPanel : Panel
    {
        public event Action<int> SlotClicked;
        public event Action SignClicked;
        public event Action SignatureClearClicked;
        public event Action SignatureConfirmClicked;
        public event Action SignatureCancelClicked;
        public event Action<float> SignatureCoverageChanged;

        public SkinPicker SkinPicker => _skinPicker;

        [Header("Inventory")]
        [SerializeField] private SkinPicker _skinPicker;

        [Header("Contract")]
        [SerializeField] private ContractSlotView[] _slots;
        [SerializeField] private Transform _outcomesRoot;
        [SerializeField] private ContractOutcomeView _outcomeViewPrefab;
        [SerializeField] private Transform _outcomesInactiveRoot;
        [SerializeField] private ScrollRect _outcomesScroll;
        [FormerlySerializedAs("_outcomesHint")]
        [SerializeField] private GameObject _outcomesEmpty;
        [SerializeField] private TextedCurrencyView _inputsValue;
        [SerializeField] private TMP_Text _outcomePrice;
        [SerializeField] private string _outcomePriceFormat = "{0} – {1}";
        [SerializeField] private string _emptyOutcomePriceText = "—";
        [SerializeField] private TMP_Text _signCountText;
        [SerializeField] private string _signCountFormat = "· {0}/{1}";
        [SerializeField] private Button _signButton;
        [SerializeField] private CanvasGroup _inputGroup;

        [Header("Signature")]
        [SerializeField] private GameObject _signaturePopup;
        [SerializeField] private SignaturePad _signaturePad;
        [SerializeField] private Button _signatureClearButton;
        [SerializeField] private Button _signatureConfirmButton;
        [SerializeField] private Button _signatureCancelButton;
        [SerializeField] private ContractSignatureStatus _signatureStatus;
        [SerializeField] private SkinCard[] _signatureInputs;
        [SerializeField] private TextedCurrencyView _signatureInputsValue;
        [SerializeField] private TMP_Text _signatureOutcomePrice;
        [SerializeField] private ContractOutcomeTeaser _outcomeTeaser;
        [SerializeField] private Button _signatureCloseButton;

        [Header("Portrait")]
        [SerializeField] private PickerPortraitScroll _portraitScroll;

        private readonly List<ContractOutcomeView> _outcomeViews = new List<ContractOutcomeView>();
        private ComponentPool<ContractOutcomeView> _outcomesPool;
        private readonly List<SkinConfig> _shownOutcomeConfigs = new List<SkinConfig>();

        private void OnEnable()
        {
            for (var index = 0; index < _slots.Length; index++)
            {
                _slots[index].Clicked += SlotClickHandle;
                _slots[index].EmptyClicked += SlotEmptyClickHandle;
            }

            _signButton.onClick.AddListener(SignButtonClickHandle);
            _signatureClearButton.onClick.AddListener(SignatureClearButtonClickHandle);
            _signatureConfirmButton.onClick.AddListener(SignatureConfirmButtonClickHandle);
            _signatureCancelButton.onClick.AddListener(SignatureCancelButtonClickHandle);
            _signatureCloseButton.onClick.AddListener(SignatureCancelButtonClickHandle);
            _signaturePad.CoverageChanged += SignatureCoverageChangeHandle;
        }

        public void SetSlot(int index, SkinCardData data)
        {
            _slots[index].SetCard(data);
            _signatureInputs[index].SetData(data);
        }

        public void SetSlotEmpty(int index, bool isNext)
        {
            _slots[index].SetEmpty(isNext);
            _signatureInputs[index].Clear();
        }

        public void SetSummary(int inputsCount, int requiredCount, float inputsValue, SkinPriceBounds outcomePrice, bool hasOutcomes)
        {
            _inputsValue.SetView(inputsValue);
            _signatureInputsValue.SetView(inputsValue);

            _signCountText.text = inputsCount < requiredCount
                ? string.Format(_signCountFormat, inputsCount, requiredCount)
                : string.Empty;

            if (hasOutcomes == false)
            {
                _outcomePrice.text = _emptyOutcomePriceText;
                _signatureOutcomePrice.text = _emptyOutcomePriceText;
                return;
            }

            _outcomePrice.text = string.Format(
                _outcomePriceFormat,
                NumberCounterFormatter.FormatMoney(outcomePrice.Min.ToUnits()),
                NumberCounterFormatter.FormatMoney(outcomePrice.Max.ToUnits()));

            _signatureOutcomePrice.text = _outcomePrice.text;
        }

        public void SetOutcomes(IReadOnlyList<ContractOutcomeView.Data> outcomes)
        {
            _outcomesPool ??= new ComponentPool<ContractOutcomeView>(_outcomeViewPrefab, _outcomesInactiveRoot);

            while (_outcomeViews.Count > outcomes.Count)
            {
                var last = _outcomeViews[_outcomeViews.Count - 1];
                _outcomeViews.RemoveAt(_outcomeViews.Count - 1);

                last.Clear();
                _outcomesPool.Release(last);
            }

            while (_outcomeViews.Count < outcomes.Count)
            {
                _outcomeViews.Add(_outcomesPool.Get(_outcomesRoot));
            }

            var isChanged = outcomes.Count != _shownOutcomeConfigs.Count;

            for (var index = 0; index < outcomes.Count; index++)
            {
                _outcomeViews[index].SetView(outcomes[index]);

                if (isChanged == false && outcomes[index].Card.Config != _shownOutcomeConfigs[index])
                {
                    isChanged = true;
                }
            }

            _shownOutcomeConfigs.Clear();

            foreach (var outcome in outcomes)
            {
                _shownOutcomeConfigs.Add(outcome.Card.Config);
            }

            if (isChanged == true)
            {
                ResetOutcomesScroll();
                SetOutcomeTeaser(outcomes);
            }

            _outcomesEmpty.SetActive(outcomes.Count == 0);
        }

        public void SetSignInteractable(bool isInteractable)
        {
            _signButton.interactable = isInteractable;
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

        public int SlotsCount => _slots.Length;

        public void ShowSignature()
        {
            SkinPicker.CloseDropdowns();
            _signaturePopup.SetActive(true);
            _signaturePad.Clear();
            SetSignatureButtonsInteractable(true);
            _signatureStatus.ResetView();
            _signatureConfirmButton.interactable = false;
        }

        public void HideSignature()
        {
            _signaturePopup.SetActive(false);
        }

        public void ClearSignature()
        {
            _signaturePad.Clear();
        }

        public void SetSignatureProgress(float progress)
        {
            _signatureConfirmButton.interactable = progress >= 1f;
            _signatureStatus.SetProgress(progress, progress > 0f);
        }

        public void SetSignatureButtonsInteractable(bool isInteractable)
        {
            _signatureClearButton.interactable = isInteractable;
            _signatureCancelButton.interactable = isInteractable;
            _signatureCloseButton.interactable = isInteractable;
            _signatureConfirmButton.interactable = isInteractable;
        }

        private void ResetOutcomesScroll()
        {
            if (_outcomesScroll.isActiveAndEnabled == false)
            {
                return;
            }

            _outcomesScroll.verticalNormalizedPosition = 1f;
        }

        private void SetOutcomeTeaser(IReadOnlyList<ContractOutcomeView.Data> outcomes)
        {
            if (outcomes.Count == 0)
            {
                _outcomeTeaser.Clear();
                return;
            }

            var sources = outcomes
                .Select(outcome => outcome.Card.Icon)
                .ToList();

            _outcomeTeaser.SetView(outcomes[0].Card.RarityVisual.RarityMainColor, sources);
        }

        private void SlotClickHandle(ContractSlotView sender)
        {
            SlotClicked?.Invoke(Array.IndexOf(_slots, sender));
        }

        private void SlotEmptyClickHandle()
        {
            _portraitScroll.ScrollToPicker();
        }

        private void SignButtonClickHandle()
        {
            SignClicked?.Invoke();
        }

        private void SignatureClearButtonClickHandle()
        {
            SignatureClearClicked?.Invoke();
        }

        private void SignatureConfirmButtonClickHandle()
        {
            SignatureConfirmClicked?.Invoke();
        }

        private void SignatureCancelButtonClickHandle()
        {
            SignatureCancelClicked?.Invoke();
        }

        private void SignatureCoverageChangeHandle(float coverage)
        {
            SignatureCoverageChanged?.Invoke(coverage);
        }

        private void OnDisable()
        {
            foreach (var slot in _slots)
            {
                slot.Clicked -= SlotClickHandle;
                slot.EmptyClicked -= SlotEmptyClickHandle;
            }

            _signButton.onClick.RemoveListener(SignButtonClickHandle);
            _signatureClearButton.onClick.RemoveListener(SignatureClearButtonClickHandle);
            _signatureConfirmButton.onClick.RemoveListener(SignatureConfirmButtonClickHandle);
            _signatureCancelButton.onClick.RemoveListener(SignatureCancelButtonClickHandle);
            _signatureCloseButton.onClick.RemoveListener(SignatureCancelButtonClickHandle);
            _signaturePad.CoverageChanged -= SignatureCoverageChangeHandle;
        }
    }
}
