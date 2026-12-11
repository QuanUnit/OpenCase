using Features.Skins.Data;
using Features.Skins.UI.Cards;
using Shared.UI.Effects;
using UnityEngine;
using UnityEngine.UI;

namespace Features.SlotMachine.UI
{
    public class SkinSlot : Slot
    {
        [SerializeField] private SkinCard _card;
        [SerializeField] private Image _winOutline;
        [SerializeField] private PulseGlow _winGlow;
        [SerializeField] private ScalePunch _winPunch;

        public void SetData(SkinCardData data)
        {
            var rarityColor = data.RarityVisual.RarityMainColor;

            _card.SetData(data);
            _winOutline.color = new Color(rarityColor.r, rarityColor.g, rarityColor.b, _winOutline.color.a);
            _winOutline.gameObject.SetActive(false);
        }

        public override void PlayWin()
        {
            _winOutline.gameObject.SetActive(true);
            _winGlow.Play();
            _winPunch.Play();
        }
    }
}
