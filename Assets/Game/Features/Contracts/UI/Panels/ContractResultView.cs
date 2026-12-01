using Shared.ContentLoading;
using Shared.UI;
using Shared.UI.Effects;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Contracts.UI.Panels
{
    public class ContractResultView : MonoBehaviour
    {
        [SerializeField] private AsyncImage _icon;
        [SerializeField] private TMP_Text _name;
        [SerializeField] private TextedCurrencyView _price;
        [SerializeField] private Image _rarityStrip;
        [SerializeField] private Image _rarityGlow;
        [SerializeField, Range(0f, 1f)] private float _rarityGlowAlpha = 0.3f;
        [SerializeField] private ScalePunch _punch;

        public void Show(Data data)
        {
            gameObject.SetActive(true);

            _icon.Bind(data.Icon);
            _name.text = data.Name;
            _price.SetView(data.Price);
            _rarityStrip.color = data.RarityColor;
            _rarityGlow.color = new Color(data.RarityColor.r, data.RarityColor.g, data.RarityColor.b, _rarityGlowAlpha);

            _punch.Play();
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        public struct Data
        {
            public ContentImageSource Icon;
            public string Name;
            public float Price;
            public Color RarityColor;
        }
    }
}
