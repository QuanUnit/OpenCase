using System;
using TMPro;
using UnityEngine;

namespace Shared.UI.Theme
{
    [CreateAssetMenu(menuName = "Configs/Shared/" + nameof(UiTheme), fileName = nameof(UiTheme))]
    public class UiTheme : ScriptableObject
    {
        public Color Background => _background;
        public Color Surface => _surface;
        public Color SurfaceRaised => _surfaceRaised;
        public Color Stroke => _stroke;
        public Color StrokeStrong => _strokeStrong;
        public Color TextPrimary => _textPrimary;
        public Color TextMuted => _textMuted;
        public Color TextFaint => _textFaint;
        public Color Accent => _accent;
        public Color AccentLight => _accentLight;
        public Color AccentInk => _accentInk;
        public Color Success => _success;
        public Color SuccessInk => _successInk;
        public Color Danger => _danger;
        public Color DangerInk => _dangerInk;
        public Color DisabledFill => _disabledFill;
        public Color Overlay => _overlay;
        public Color Scrim => _scrim;
        public Color StatTrak => _statTrak;
        public Color Souvenir => _souvenir;

        public TMP_FontAsset BodyFont => _bodyFont;
        public TMP_FontAsset HeadingFont => _headingFont;
        public float Heading1Size => _heading1Size;
        public float Heading1CharacterSpacing => _heading1CharacterSpacing;
        public float Heading2Size => _heading2Size;
        public float BodySize => _bodySize;
        public float CaptionSize => _captionSize;
        public float NumberSize => _numberSize;
        public float RevealNameSize => _revealNameSize;
        public float RevealPriceSize => _revealPriceSize;

        public Sprite RoundedRect12 => _roundedRect12;
        public Sprite RoundedRect16 => _roundedRect16;
        public Sprite RoundedRect24 => _roundedRect24;
        public Sprite Pill => _pill;
        public Sprite RoundedOutline16 => _roundedOutline16;
        public Sprite SoftGlow => _softGlow;
        public Sprite VerticalGradient => _verticalGradient;
        public Sprite Circle => _circle;

        public Sprite CoinIcon => _coinIcon;
        public Sprite BoxIcon => _boxIcon;
        public Sprite GridIcon => _gridIcon;
        public Sprite CloseIcon => _closeIcon;
        public Sprite CheckIcon => _checkIcon;
        public Sprite CaseIcon => _caseIcon;

        public float SpacingSmall => _spacingSmall;
        public float SpacingMedium => _spacingMedium;
        public float SpacingLarge => _spacingLarge;
        public float ButtonHeight => _buttonHeight;
        public float ButtonSecondaryHeight => _buttonSecondaryHeight;
        public float ChipHeight => _chipHeight;
        public float MinTouchSize => _minTouchSize;
        public float RarityStripThickness => _rarityStripThickness;
        public float RarityGlowAlpha => _rarityGlowAlpha;

        public float FastDuration => _fastDuration;
        public float BaseDuration => _baseDuration;
        public float CounterDuration => _counterDuration;
        public float WinPunchScale => _winPunchScale;
        public float WinPunchDuration => _winPunchDuration;
        public float ScreenFlashAlpha => _screenFlashAlpha;
        public float ScreenFlashDuration => _screenFlashDuration;

        [Header("Colors")]
        [SerializeField] private Color _background = new Color32(0x0A, 0x0C, 0x11, 0xFF);
        [SerializeField] private Color _surface = new Color32(0x13, 0x16, 0x1E, 0xFF);
        [SerializeField] private Color _surfaceRaised = new Color32(0x1B, 0x1F, 0x2A, 0xFF);
        [SerializeField] private Color _stroke = new Color32(0x25, 0x2A, 0x36, 0xFF);
        [SerializeField] private Color _strokeStrong = new Color32(0x33, 0x39, 0x48, 0xFF);
        [SerializeField] private Color _textPrimary = new Color32(0xF2, 0xF4, 0xF8, 0xFF);
        [SerializeField] private Color _textMuted = new Color32(0x8B, 0x93, 0xA5, 0xFF);
        [SerializeField] private Color _textFaint = new Color32(0x5B, 0x62, 0x73, 0xFF);
        [SerializeField] private Color _accent = new Color32(0xFF, 0x8A, 0x1F, 0xFF);
        [SerializeField] private Color _accentLight = new Color32(0xFF, 0xB5, 0x47, 0xFF);
        [SerializeField] private Color _accentInk = new Color32(0x14, 0x0A, 0x02, 0xFF);
        [SerializeField] private Color _success = new Color32(0x33, 0xC4, 0x7A, 0xFF);
        [SerializeField] private Color _successInk = new Color32(0x04, 0x17, 0x0C, 0xFF);
        [SerializeField] private Color _danger = new Color32(0xF0, 0x48, 0x5A, 0xFF);
        [SerializeField] private Color _dangerInk = new Color32(0x1A, 0x05, 0x08, 0xFF);
        [SerializeField] private Color _disabledFill = new Color32(0x1B, 0x1F, 0x2A, 0xFF);
        [SerializeField] private Color _overlay = new Color32(0x04, 0x05, 0x08, 0xD1);
        [SerializeField] private Color _scrim = new Color(0f, 0f, 0f, 0.35f);
        [SerializeField] private Color _statTrak = new Color32(0xCF, 0x6A, 0x32, 0xFF);
        [SerializeField] private Color _souvenir = new Color32(0xFF, 0xD7, 0x00, 0xFF);

        [Header("Typography")]
        [SerializeField] private TMP_FontAsset _bodyFont;
        [SerializeField] private TMP_FontAsset _headingFont;
        [SerializeField] private float _heading1Size = 48f;
        [SerializeField] private float _heading1CharacterSpacing = 2f;
        [SerializeField] private float _heading2Size = 34f;
        [SerializeField] private float _bodySize = 26f;
        [SerializeField] private float _captionSize = 20f;
        [SerializeField] private float _numberSize = 28f;
        [SerializeField] private float _revealNameSize = 40f;
        [SerializeField] private float _revealPriceSize = 44f;

        [Header("Shapes")]
        [SerializeField] private Sprite _roundedRect12;
        [SerializeField] private Sprite _roundedRect16;
        [SerializeField] private Sprite _roundedRect24;
        [SerializeField] private Sprite _pill;
        [SerializeField] private Sprite _roundedOutline16;
        [SerializeField] private Sprite _softGlow;
        [SerializeField] private Sprite _verticalGradient;
        [SerializeField] private Sprite _circle;

        [Header("Icons")]
        [SerializeField] private Sprite _coinIcon;
        [SerializeField] private Sprite _boxIcon;
        [SerializeField] private Sprite _gridIcon;
        [SerializeField] private Sprite _closeIcon;
        [SerializeField] private Sprite _checkIcon;
        [SerializeField] private Sprite _caseIcon;

        [Header("Layout")]
        [SerializeField] private float _spacingSmall = 16f;
        [SerializeField] private float _spacingMedium = 24f;
        [SerializeField] private float _spacingLarge = 32f;
        [SerializeField] private float _buttonHeight = 72f;
        [SerializeField] private float _buttonSecondaryHeight = 64f;
        [SerializeField] private float _chipHeight = 28f;
        [SerializeField] private float _minTouchSize = 64f;
        [SerializeField] private float _rarityStripThickness = 4f;
        [SerializeField, Range(0f, 1f)] private float _rarityGlowAlpha = 0.3f;

        [Header("Motion")]
        [SerializeField] private float _fastDuration = 0.12f;
        [SerializeField] private float _baseDuration = 0.25f;
        [SerializeField] private float _counterDuration = 0.4f;
        [SerializeField] private float _winPunchScale = 1.12f;
        [SerializeField] private float _winPunchDuration = 0.35f;
        [SerializeField, Range(0f, 1f)] private float _screenFlashAlpha = 0.14f;
        [SerializeField] private float _screenFlashDuration = 0.4f;

        public Color GetColor(UiColorToken token)
        {
            switch (token)
            {
                case UiColorToken.Background:
                    return _background;
                case UiColorToken.Surface:
                    return _surface;
                case UiColorToken.SurfaceRaised:
                    return _surfaceRaised;
                case UiColorToken.Stroke:
                    return _stroke;
                case UiColorToken.TextPrimary:
                    return _textPrimary;
                case UiColorToken.TextMuted:
                    return _textMuted;
                case UiColorToken.Accent:
                    return _accent;
                case UiColorToken.AccentLight:
                    return _accentLight;
                case UiColorToken.Success:
                    return _success;
                case UiColorToken.Danger:
                    return _danger;
                case UiColorToken.Overlay:
                    return _overlay;
                case UiColorToken.Scrim:
                    return _scrim;
                case UiColorToken.StrokeStrong:
                    return _strokeStrong;
                case UiColorToken.TextFaint:
                    return _textFaint;
                case UiColorToken.AccentInk:
                    return _accentInk;
                case UiColorToken.SuccessInk:
                    return _successInk;
                case UiColorToken.DangerInk:
                    return _dangerInk;
                case UiColorToken.DisabledFill:
                    return _disabledFill;
                default:
                    throw new ArgumentOutOfRangeException(nameof(token), token, null);
            }
        }

        public Color GetColor(UiColorToken token, float alpha)
        {
            var color = GetColor(token);
            color.a = alpha;

            return color;
        }
    }
}
