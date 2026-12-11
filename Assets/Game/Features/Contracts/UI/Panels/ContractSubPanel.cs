using System;
using System.Collections.Generic;
using System.Linq;
using Features.Inventory.UI.Panels;
using Features.Skins.Data;
using QCore.UISystem.Panels;
using Shared.UI;
using TMPro;
using UnityEngine;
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
        [SerializeField] private GameObject _outcomesHint;
        [SerializeField] private TMP_Text _inputsCountText;
        [SerializeField] private string _inputsCountFormat = "{0} / {1}";
        [SerializeField] private TextedCurrencyView _inputsValue;
        [SerializeField] private Button _signButton;
        [SerializeField] private CanvasGroup _inputGroup;

        [Header("Signature")]
        [SerializeField] private GameObject _signaturePopup;
        [SerializeField] private SignaturePad _signaturePad;
        [SerializeField] private Button _signatureClearButton;
        [SerializeField] private Button _signatureConfirmButton;
        [SerializeField] private Button _signatureCancelButton;

        private readonly List<ContractOutcomeView> _outcomeViews = new List<ContractOutcomeView>();

        private void OnEnable()
        {
            for (var index = 0; index < _slots.Length; index++)
            {
                _slots[index].SetNumber(index + 1);
                _slots[index].Clicked += SlotClickHandle;
            }

            _signButton.onClick.AddListener(SignButtonClickHandle);
            _signatureClearButton.onClick.AddListener(SignatureClearButtonClickHandle);
            _signatureConfirmButton.onClick.AddListener(SignatureConfirmButtonClickHandle);
            _signatureCancelButton.onClick.AddListener(SignatureCancelButtonClickHandle);
            _signaturePad.CoverageChanged += SignatureCoverageChangeHandle;
        }

        public void SetSlot(int index, SkinCardData data)
        {
            _slots[index].SetCard(data);
        }

        public void SetSlotEmpty(int index)
        {
            _slots[index].SetEmpty();
        }

        public void SetSummary(int inputsCount, int requiredCount, float inputsValue)
        {
            _inputsCountText.text = string.Format(_inputsCountFormat, inputsCount, requiredCount);
            _inputsValue.SetView(inputsValue);
        }

        public void SetOutcomes(IReadOnlyList<ContractOutcomeView.Data> outcomes)
        {
            while (_outcomeViews.Count > outcomes.Count)
            {
                var last = _outcomeViews[_outcomeViews.Count - 1];
                _outcomeViews.RemoveAt(_outcomeViews.Count - 1);
                Destroy(last.gameObject);
            }

            while (_outcomeViews.Count < outcomes.Count)
            {
                _outcomeViews.Add(Instantiate(_outcomeViewPrefab, _outcomesRoot));
            }

            for (var index = 0; index < outcomes.Count; index++)
            {
                _outcomeViews[index].SetView(outcomes[index]);
            }

            _outcomesHint.SetActive(outcomes.Count == 0);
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
            SetSignatureConfirmInteractable(false);
        }

        public void HideSignature()
        {
            _signaturePopup.SetActive(false);
        }

        public void ClearSignature()
        {
            _signaturePad.Clear();
        }

        public void SetSignatureConfirmInteractable(bool isInteractable)
        {
            _signatureConfirmButton.interactable = isInteractable;
        }

        public void SetSignatureButtonsInteractable(bool isInteractable)
        {
            _signatureClearButton.interactable = isInteractable;
            _signatureCancelButton.interactable = isInteractable;
            _signatureConfirmButton.interactable = isInteractable;
        }

        private void SlotClickHandle(ContractSlotView sender)
        {
            SlotClicked?.Invoke(Array.IndexOf(_slots, sender));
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
            }

            _signButton.onClick.RemoveListener(SignButtonClickHandle);
            _signatureClearButton.onClick.RemoveListener(SignatureClearButtonClickHandle);
            _signatureConfirmButton.onClick.RemoveListener(SignatureConfirmButtonClickHandle);
            _signatureCancelButton.onClick.RemoveListener(SignatureCancelButtonClickHandle);
            _signaturePad.CoverageChanged -= SignatureCoverageChangeHandle;
        }
    }
}
