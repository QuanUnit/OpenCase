using System;
using System.Collections.Generic;
using Features.Showcase.Data;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Showcase.UI.Panels
{
    public class ShowcaseBankPopup : MonoBehaviour
    {
        public event Action CloseClicked;
        public event Action UpgradeClicked;

        public bool IsShown => gameObject.activeSelf;

        [SerializeField] private List<ShowcaseBankLevelView> _levels = new List<ShowcaseBankLevelView>();
        [SerializeField] private Button _closeButton;

        private void OnEnable()
        {
            _closeButton.onClick.AddListener(CloseButtonClickHandle);

            foreach (var level in _levels)
            {
                level.BuyClicked += LevelBuyClickHandle;
            }
        }

        public void Show()
        {
            gameObject.SetActive(true);
        }

        public void SetLevelsCount(int count)
        {
            for (var index = 0; index < _levels.Count; index++)
            {
                _levels[index].gameObject.SetActive(index < count);
            }
        }

        public void SetLevel(int index, float capacity, float capacityGain, float upgradeCost, ShowcaseBankLevelState state, bool canBuy)
        {
            _levels[index].Set(index + 1, capacity, capacityGain, upgradeCost, state, canBuy);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        private void CloseButtonClickHandle()
        {
            CloseClicked?.Invoke();
        }

        private void LevelBuyClickHandle()
        {
            UpgradeClicked?.Invoke();
        }

        private void OnDisable()
        {
            _closeButton.onClick.RemoveListener(CloseButtonClickHandle);

            foreach (var level in _levels)
            {
                level.BuyClicked -= LevelBuyClickHandle;
            }
        }
    }
}
