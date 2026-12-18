using System.Globalization;
using Features.Skins.Data;
using Features.Skins.UI.Cards;
using TMPro;
using UnityEngine;

namespace Features.Contracts.UI.Panels
{
    public class ContractOutcomeView : MonoBehaviour
    {
        [SerializeField] private SkinCard _card;
        [SerializeField] private TMP_Text _chance;
        [SerializeField] private string _chanceFormat = "{0:0.0}%";

        public void SetView(Data data)
        {
            _card.SetData(data.Card);
            _chance.text = string.Format(CultureInfo.InvariantCulture, _chanceFormat, data.Chance * 100f);
        }

        public void Clear()
        {
            _card.Clear();
        }

        public struct Data
        {
            public SkinCardData Card;
            public float Chance;
        }
    }
}
