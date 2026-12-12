using Features.Cases.Data;
using NUnit.Framework;
using UnityEngine;

namespace Features.Cases.Tests.EditMode
{
    public class CaseAccentColorsTests
    {
        private readonly Color _fallbackColor = new Color32(0xBE, 0xC8, 0xD7, 0xFF);

        [Test]
        public void Resolve_EmptyColor_ReturnsFallback()
        {
            var color = CaseAccentColors.Resolve(default, _fallbackColor);

            Assert.That(color, Is.EqualTo(_fallbackColor));
        }

        [Test]
        public void Resolve_FilledColor_ReturnsIt()
        {
            var accentColor = new Color(0.27f, 0.88f, 0.9f, 1f);

            var color = CaseAccentColors.Resolve(accentColor, _fallbackColor);

            Assert.That(color, Is.EqualTo(accentColor));
        }
    }
}
