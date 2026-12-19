using NUnit.Framework;
using Shared.UI.Theme;
using UnityEditor;
using UnityEngine;

namespace Shared.Tests.EditMode
{
    public class UiThemeAssetTests
    {
        private const string ThemePath = "Assets/Game/Shared/Content/Configs/UiTheme.asset";

        private UiTheme _theme;

        [SetUp]
        public void SetUp()
        {
            _theme = AssetDatabase.LoadAssetAtPath<UiTheme>(ThemePath);
        }

        [Test]
        public void Asset_AtConfigsPath_Exists()
        {
            Assert.IsTrue(_theme != null);
        }

        [TestCase(UiColorToken.Background, "0A0C11FF")]
        [TestCase(UiColorToken.Surface, "13161EFF")]
        [TestCase(UiColorToken.SurfaceRaised, "1B1F2AFF")]
        [TestCase(UiColorToken.Stroke, "252A36FF")]
        [TestCase(UiColorToken.TextPrimary, "F2F4F8FF")]
        [TestCase(UiColorToken.TextMuted, "8B93A5FF")]
        [TestCase(UiColorToken.Accent, "FF8A1FFF")]
        [TestCase(UiColorToken.AccentLight, "FFB547FF")]
        [TestCase(UiColorToken.Success, "33C47AFF")]
        [TestCase(UiColorToken.Danger, "F0485AFF")]
        [TestCase(UiColorToken.Overlay, "040508D1")]
        [TestCase(UiColorToken.StrokeStrong, "333948FF")]
        [TestCase(UiColorToken.TextFaint, "5B6273FF")]
        [TestCase(UiColorToken.AccentInk, "140A02FF")]
        [TestCase(UiColorToken.SuccessInk, "04170CFF")]
        [TestCase(UiColorToken.DangerInk, "1A0508FF")]
        [TestCase(UiColorToken.DisabledFill, "1B1F2AFF")]
        public void GetColor_Token_MatchesSpecHex(UiColorToken token, string expected)
        {
            var color = _theme.GetColor(token);

            Assert.AreEqual(expected, ColorUtility.ToHtmlStringRGBA(color));
        }

        [Test]
        public void Fonts_Assigned_AreRubik()
        {
            Assert.IsTrue(_theme.BodyFont != null);
            Assert.IsTrue(_theme.HeadingFont != null);
            Assert.AreEqual("RubikMedium SDF", _theme.BodyFont.name);
            Assert.AreEqual("RubikBold SDF", _theme.HeadingFont.name);
        }

        [Test]
        public void Sprites_All_AreAssigned()
        {
            var sprites = new[]
            {
                _theme.RoundedRect12, _theme.RoundedRect16, _theme.RoundedRect24, _theme.Pill,
                _theme.RoundedOutline16, _theme.SoftGlow, _theme.VerticalGradient, _theme.Circle,
                _theme.CoinIcon, _theme.BoxIcon, _theme.GridIcon, _theme.CloseIcon, _theme.CheckIcon, _theme.CaseIcon
            };

            foreach (var sprite in sprites)
            {
                Assert.IsTrue(sprite != null);
            }
        }

        [Test]
        public void Asset_Typography_MatchSpec()
        {
            Assert.AreEqual(48f, _theme.Heading1Size);
            Assert.AreEqual(2f, _theme.Heading1CharacterSpacing);
            Assert.AreEqual(34f, _theme.Heading2Size);
            Assert.AreEqual(26f, _theme.BodySize);
            Assert.AreEqual(20f, _theme.CaptionSize);
            Assert.AreEqual(28f, _theme.NumberSize);
            Assert.AreEqual(72f, _theme.ButtonHeight);
            Assert.AreEqual(64f, _theme.ButtonSecondaryHeight);
            Assert.AreEqual(28f, _theme.ChipHeight);
            Assert.AreEqual(64f, _theme.MinTouchSize);
            Assert.AreEqual(40f, _theme.RevealNameSize);
            Assert.AreEqual(44f, _theme.RevealPriceSize);
        }

        [Test]
        public void Asset_StatTrakAndSouvenir_MatchSpec()
        {
            Assert.AreEqual("CF6A32FF", ColorUtility.ToHtmlStringRGBA(_theme.StatTrak));
            Assert.AreEqual("FFD700FF", ColorUtility.ToHtmlStringRGBA(_theme.Souvenir));
        }

        [Test]
        public void SlicedSprites_Borders_MatchRadius()
        {
            Assert.AreEqual(new Vector4(12f, 12f, 12f, 12f), _theme.RoundedRect12.border);
            Assert.AreEqual(new Vector4(16f, 16f, 16f, 16f), _theme.RoundedRect16.border);
            Assert.AreEqual(new Vector4(24f, 24f, 24f, 24f), _theme.RoundedRect24.border);
            Assert.AreEqual(new Vector4(32f, 32f, 32f, 32f), _theme.Pill.border);
            Assert.AreEqual(new Vector4(16f, 16f, 16f, 16f), _theme.RoundedOutline16.border);
        }
    }
}
