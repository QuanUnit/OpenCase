using System;
using TMPro;
using UnityEngine;

namespace Shared.UI.Layout.Orientation
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(TMP_Text))]
    public class OrientationText : OrientationAdapter
    {
        [SerializeField] private Profile _landscape = new Profile();
        [SerializeField] private Profile _portrait = new Profile();

        private bool IsAutoSizingManaged => _landscape.MinFontSize > 0f || _portrait.MinFontSize > 0f;
        private bool IsWrappingManaged => _landscape.WrappingMode != _portrait.WrappingMode;

        public override void Apply(LayoutOrientation orientation)
        {
            var text = GetComponent<TMP_Text>();
            var profile = GetProfile(orientation);

            if (IsAutoSizingManaged == true)
            {
                ApplyAutoSizing(text, profile);
            }

            if (IsWrappingManaged == true)
            {
                text.textWrappingMode = profile.WrappingMode;
            }

            text.fontSize = profile.FontSize;
            text.alignment = profile.Alignment;
        }

        public override void Capture(LayoutOrientation orientation)
        {
            var text = GetComponent<TMP_Text>();
            var profile = GetProfile(orientation);

            profile.FontSize = text.enableAutoSizing == true ? text.fontSizeMax : text.fontSize;
            profile.MinFontSize = text.enableAutoSizing == true ? text.fontSizeMin : 0f;
            profile.Alignment = text.alignment;
            profile.WrappingMode = text.textWrappingMode;
        }

        private void ApplyAutoSizing(TMP_Text text, Profile profile)
        {
            var isAutoSizing = profile.MinFontSize > 0f;

            if (isAutoSizing == true)
            {
                text.fontSizeMin = profile.MinFontSize;
                text.fontSizeMax = profile.FontSize;
            }

            text.enableAutoSizing = isAutoSizing;
        }

        private Profile GetProfile(LayoutOrientation orientation)
        {
            return orientation == LayoutOrientation.Portrait ? _portrait : _landscape;
        }

        [Serializable]
        private class Profile
        {
            public float FontSize;
            public float MinFontSize;
            public TextAlignmentOptions Alignment;
            public TextWrappingModes WrappingMode;
        }
    }
}
