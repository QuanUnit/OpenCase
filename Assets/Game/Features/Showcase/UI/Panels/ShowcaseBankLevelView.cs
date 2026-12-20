using System;
using Features.Showcase.Data;
using Shared.UI.Effects;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Showcase.UI.Panels
{
    public class ShowcaseBankLevelView : MonoBehaviour
    {
        public event Action BuyClicked;

        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private GameObject _nextFrame;
        [SerializeField] private TMP_Text _levelText;
        [SerializeField] private TMP_Text _capacityText;
        [SerializeField] private GameObject _ownedRoot;
        [SerializeField] private Button _buyButton;
        [SerializeField] private TMP_Text _buyPriceText;
        [SerializeField] private GameObject _lockedRoot;
        [SerializeField] private TMP_Text _lockedPriceText;
        [SerializeField, Range(0f, 1f)] private float _lockedAlpha = 0.6f;
        [SerializeField] private string _levelFormat = "LV {0}";

        private void OnEnable()
        {
            _buyButton.onClick.AddListener(BuyButtonClickHandle);
        }

        public void Set(int levelNumber, float capacity, float upgradeCost, ShowcaseBankLevelState state, bool canBuy)
        {
            var price = NumberCounterFormatter.FormatMoney(upgradeCost);

            _levelText.text = string.Format(_levelFormat, levelNumber);
            _capacityText.text = NumberCounterFormatter.FormatMoney(capacity);
            _canvasGroup.alpha = state == ShowcaseBankLevelState.Locked ? _lockedAlpha : 1f;
            _nextFrame.SetActive(state == ShowcaseBankLevelState.Next);
            _ownedRoot.SetActive(state == ShowcaseBankLevelState.Owned);
            _buyButton.gameObject.SetActive(state == ShowcaseBankLevelState.Next);
            _buyButton.interactable = canBuy;
            _buyPriceText.text = price;
            _lockedRoot.SetActive(state == ShowcaseBankLevelState.Locked);
            _lockedPriceText.text = price;
        }

        private void BuyButtonClickHandle()
        {
            BuyClicked?.Invoke();
        }

        private void OnDisable()
        {
            _buyButton.onClick.RemoveListener(BuyButtonClickHandle);
        }
    }
}
