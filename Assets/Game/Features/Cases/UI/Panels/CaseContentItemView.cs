using Features.Skins.Data;
using Features.Skins.UI.Cards;
using UnityEngine;

namespace Features.Cases.UI.Panels
{
    public class CaseContentItemView : MonoBehaviour
    {
        [SerializeField] private SkinCard _card;

        public void SetView(SkinCardData data)
        {
            _card.SetData(data);
        }
    }
}
