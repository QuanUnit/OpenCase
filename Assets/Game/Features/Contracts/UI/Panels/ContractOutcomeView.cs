using System.Globalization;
using Shared.ContentLoading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Contracts.UI.Panels
{
    public class ContractOutcomeView : MonoBehaviour
    {
        [SerializeField] private AsyncImage _icon;
        [SerializeField] private TMP_Text _name;
        [SerializeField] private TMP_Text _chance;
        [SerializeField] private Image _rarityStrip;
        [SerializeField] private string _chanceFormat = "{0:0.0}%";

        public void SetView(Data data)
        {
            _icon.Bind(data.Icon);
            _name.text = data.Name;
            _chance.text = string.Format(CultureInfo.InvariantCulture, _chanceFormat, data.Chance * 100f);
            _rarityStrip.color = data.RarityColor;
        }

        public struct Data
        {
            public ContentImageSource Icon;
            public string Name;
            public float Chance;
            public Color RarityColor;
        }
    }
}
