using System;
using System.Globalization;
using Features.Skins.Data;
using Features.Skins.UI.Cards;
using TMPro;
using UnityEngine;

namespace Features.Upgrade.UI.Panels
{
    public class UpgradeTargetOption : MonoBehaviour
    {
        public event Action<UpgradeTargetOption> Clicked;

        [SerializeField] private SkinCard _card;
        [SerializeField] private TMP_Text _chanceText;
        [SerializeField] private string _chanceFormat = "{0:0.0}%";

        private void OnEnable()
        {
            _card.Clicked += CardClickHandle;
        }

        public void SetView(Data data)
        {
            _card.SetData(data.Card);

            SetChance(data.Chance);
        }

        public void SetChance(float chance)
        {
            _chanceText.text = string.Format(CultureInfo.InvariantCulture, _chanceFormat, chance * 100f);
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

        public struct Data
        {
            public SkinCardData Card;
            public float Chance;
        }
    }
}
