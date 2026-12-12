using Features.Skins.Data;
using Shared.ContentLoading;
using Shared.UI.Effects;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.OthersDrop.UI.Views
{
    public class OthersDropItem : MonoBehaviour
    {
        [SerializeField] private AsyncImage _icon;
        [SerializeField] private Image _rarityStrip;
        [SerializeField] private Image _rarityGlow;
        [SerializeField, Range(0f, 1f)] private float _rarityGlowAlpha = 0.11f;
        [SerializeField] private TMP_Text _weaponName;
        [SerializeField] private TMP_Text _name;
        [SerializeField] private ScalePunch _appearPunch;
        [SerializeField] private GameObject[] _playerDropMarkers;

        public void SetData(SkinCardData data, bool isPlayerDrop)
        {
            var rarityColor = data.RarityVisual.RarityMainColor;
            _rarityStrip.color = rarityColor;
            _rarityGlow.color = new Color(rarityColor.r, rarityColor.g, rarityColor.b, _rarityGlowAlpha);
            _icon.Bind(data.Icon);

            var hasWeaponName = string.IsNullOrEmpty(data.WeaponName) == false;
            _weaponName.gameObject.SetActive(hasWeaponName);
            _weaponName.text = data.WeaponName;
            _name.text = data.Name;

            SetPlayerDrop(isPlayerDrop);
        }

        public void PlayAppear()
        {
            _appearPunch.Play();
        }

        public void Clear()
        {
            _icon.Clear();
            _appearPunch.Complete();
            _weaponName.text = string.Empty;
            _name.text = string.Empty;

            SetPlayerDrop(false);
        }

        private void SetPlayerDrop(bool isPlayerDrop)
        {
            foreach (var marker in _playerDropMarkers)
            {
                marker.SetActive(isPlayerDrop);
            }
        }
    }
}
