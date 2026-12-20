using System;
using Features.Skins.Data;
using Features.Skins.UI.Cards;
using Shared.UI.Effects;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Showcase.UI.Panels
{
    public class ShowcaseSlotView : MonoBehaviour
    {
        public event Action<ShowcaseSlotView> Clicked;

        public int Index { get; private set; }

        [SerializeField] private Button _button;

        [Header("Filled")]
        [SerializeField] private GameObject _filledRoot;
        [SerializeField] private SkinCard _card;
        [SerializeField] private TMP_Text _nameText;
        [SerializeField] private TMP_Text _incomeText;
        [SerializeField] private string _incomeFormat = "+{0}";

        [Header("Empty")]
        [SerializeField] private GameObject _emptyRoot;

        [Header("Buy")]
        [SerializeField] private GameObject _buyRoot;
        [SerializeField] private TMP_Text _buyTitleText;
        [SerializeField] private TMP_Text _buyPriceText;
        [SerializeField] private string _buyTitleFormat = "NEW SLOT · {0} / {1}";

        private void OnEnable()
        {
            _button.onClick.AddListener(ButtonClickHandle);
        }

        public void SetIndex(int index)
        {
            Index = index;
        }

        public void SetSkin(SkinCardData data)
        {
            ShowRoot(_filledRoot);

            _card.SetData(data);
            _nameText.text = data.Name;
        }

        public void SetIncome(float incomePerHour)
        {
            _incomeText.text = string.Format(_incomeFormat, NumberCounterFormatter.FormatMoney(incomePerHour));
        }

        public void SetEmpty()
        {
            ShowRoot(_emptyRoot);
            _card.Clear();
        }

        public void SetBuy(int slotNumber, int maxSlotsCount, float price, bool canBuy)
        {
            ShowRoot(_buyRoot);
            _card.Clear();

            _buyTitleText.text = string.Format(_buyTitleFormat, slotNumber, maxSlotsCount);
            _buyPriceText.text = NumberCounterFormatter.FormatMoney(price);
            _button.interactable = canBuy;
        }

        public void SetClickable(bool isClickable)
        {
            _button.enabled = isClickable;
        }

        public void Clear()
        {
            _card.Clear();
            _button.interactable = true;
        }

        private void ShowRoot(GameObject root)
        {
            _filledRoot.SetActive(root == _filledRoot);
            _emptyRoot.SetActive(root == _emptyRoot);
            _buyRoot.SetActive(root == _buyRoot);
            _button.interactable = true;
        }

        private void ButtonClickHandle()
        {
            Clicked?.Invoke(this);
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(ButtonClickHandle);
        }
    }
}
