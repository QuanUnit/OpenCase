using System;
using Features.Skins.Data;
using Features.Skins.UI.Cards;
using UnityEngine;

namespace Features.Upgrade.UI.Panels
{
    public class UpgradeTargetOption : MonoBehaviour
    {
        public event Action<UpgradeTargetOption> Clicked;

        [SerializeField] private SkinCard _card;

        private void OnEnable()
        {
            _card.Clicked += CardClickHandle;
        }

        public void SetView(SkinCardData data)
        {
            _card.SetData(data);
        }

        public void SetSelected(bool isSelected)
        {
            _card.SetSelected(isSelected);
        }

        private void CardClickHandle(SkinCard sender)
        {
            Clicked?.Invoke(this);
        }

        private void OnDisable()
        {
            _card.Clicked -= CardClickHandle;
        }
    }
}
