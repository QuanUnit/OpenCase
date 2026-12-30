using System;
using Features.SlotMachine.Data;
using Shared.UI.Layout;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.SlotMachine.UI
{
    [DisallowMultipleComponent]
    public class SkinSlotInfoLayout : MonoBehaviour
    {
        public SlotRevealMode Mode { get; private set; }

        [Header("Groups")]
        [SerializeField] private AxisLayoutGroup _content;
        [SerializeField] private AxisLayoutGroup _topRow;
        [SerializeField] private AxisLayoutGroup _priceRow;

        [Header("Sell")]
        [SerializeField] private LayoutElement _sellElement;
        [SerializeField] private Graphic _sellHitArea;

        [Header("Texts")]
        [SerializeField] private TMP_Text _rarity;
        [SerializeField] private TMP_Text _weaponName;
        [SerializeField] private TMP_Text _name;
        [SerializeField] private TMP_Text _price;
        [SerializeField] private TMP_Text _sellLabel;
        [SerializeField] private LayoutElement[] _chips = Array.Empty<LayoutElement>();
        [SerializeField] private TMP_Text[] _chipLabels = Array.Empty<TMP_Text>();

        [Header("Portrait limits, canvas units on screen")]
        [SerializeField, Min(0f)] private float _portraitMinTextSize = 17f;
        [SerializeField, Min(0f)] private float _portraitMinTouchHeight = 81f;

        [Header("Profiles")]
        [SerializeField] private Profile _landscape = new Profile();
        [SerializeField] private Profile _portrait = new Profile();

        public void Apply(SlotRevealMode mode, float screenScale)
        {
            Mode = mode;

            var isPortrait = mode != SlotRevealMode.Landscape;
            var profile = isPortrait == true ? _portrait : _landscape;
            var minTextSize = isPortrait == true ? _portraitMinTextSize / screenScale : 0f;
            var minTouchHeight = isPortrait == true ? _portraitMinTouchHeight / screenScale : 0f;

            ApplyGroups(profile);
            ApplySell(profile, minTouchHeight);
            ApplyTexts(profile, minTextSize);
        }

        private void ApplyGroups(Profile profile)
        {
            _content.spacing = profile.ContentSpacing;

            _topRow.Axis = profile.TopRowAxis;
            _topRow.spacing = profile.TopRowSpacing;

            _priceRow.spacing = profile.PriceSpacing;

            if (_priceRow.padding.top != profile.PriceTopPadding)
            {
                var padding = _priceRow.padding;

                _priceRow.padding = new RectOffset(padding.left, padding.right, profile.PriceTopPadding, padding.bottom);
            }
        }

        private void ApplySell(Profile profile, float minTouchHeight)
        {
            var extraHeight = Mathf.Max(0f, minTouchHeight - profile.SellHeight) / 2f;

            _sellElement.minHeight = profile.SellHeight;
            _sellElement.preferredHeight = profile.SellHeight;
            _sellHitArea.raycastPadding = new Vector4(0f, -extraHeight, 0f, -extraHeight);
        }

        private void ApplyTexts(Profile profile, float minTextSize)
        {
            ApplyTextSize(_rarity, profile.RaritySize, minTextSize);
            ApplyTextSize(_weaponName, profile.WeaponSize, minTextSize);
            ApplyTextSize(_name, profile.NameSize, minTextSize);
            ApplyTextSize(_price, profile.PriceSize, minTextSize);
            ApplyTextSize(_sellLabel, profile.SellSize, minTextSize);

            _rarity.characterSpacing = profile.RarityCharacterSpacing;

            foreach (var chip in _chips)
            {
                chip.minHeight = profile.ChipHeight;
                chip.preferredHeight = profile.ChipHeight;
            }

            foreach (var chipLabel in _chipLabels)
            {
                ApplyTextSize(chipLabel, profile.ChipSize, minTextSize);
            }
        }

        private void ApplyTextSize(TMP_Text text, float size, float minSize)
        {
            var isAutoSizing = minSize > 0f;
            var maxSize = Mathf.Max(size, minSize);

            if (isAutoSizing == true)
            {
                text.fontSizeMin = minSize;
                text.fontSizeMax = maxSize;
            }

            text.enableAutoSizing = isAutoSizing;
            text.fontSize = maxSize;
        }

        [Serializable]
        private class Profile
        {
            public float ContentSpacing;
            public RectTransform.Axis TopRowAxis = RectTransform.Axis.Horizontal;
            public float TopRowSpacing = 10f;
            public float PriceSpacing = 12f;
            public int PriceTopPadding = 10;
            public float SellHeight = 56f;
            public float ChipHeight = 28f;
            public float ChipSize = 18f;
            public float RaritySize = 16f;
            public float RarityCharacterSpacing = 12.5f;
            public float WeaponSize = 20f;
            public float NameSize = 32f;
            public float PriceSize = 34f;
            public float SellSize = 22f;
        }
    }
}
