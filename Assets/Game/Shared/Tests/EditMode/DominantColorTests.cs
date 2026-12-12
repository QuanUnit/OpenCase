using System.Collections.Generic;
using NUnit.Framework;
using Shared.Tools.Colors;
using UnityEngine;

namespace Shared.Tests.EditMode
{
    public class DominantColorTests
    {
        [Test]
        public void TryGetDominant_SolidRed_ReturnsNormalizedRed()
        {
            var pixels = Fill(100, new Color32(200, 0, 0, 255));

            var found = DominantColor.TryGetDominant(pixels, DominantColorSettings.Default, out var color);

            Assert.That(found, Is.True);
            Assert.That(color, Is.EqualTo(new Color32(230, 0, 0, 255)));
        }

        [Test]
        public void TryGetDominant_OnlyGreyPixels_ReturnsFalse()
        {
            var pixels = Fill(100, new Color32(150, 150, 155, 255));

            var found = DominantColor.TryGetDominant(pixels, DominantColorSettings.Default, out _);

            Assert.That(found, Is.False);
        }

        [Test]
        public void TryGetDominant_TransparentPixels_ReturnsFalse()
        {
            var pixels = Fill(100, new Color32(255, 0, 0, 100));

            var found = DominantColor.TryGetDominant(pixels, DominantColorSettings.Default, out _);

            Assert.That(found, Is.False);
        }

        [Test]
        public void TryGetDominant_DarkPixelsIgnored()
        {
            var pixels = Fill(100, new Color32(40, 0, 0, 255));
            pixels.AddRange(Fill(20, new Color32(0, 0, 200, 255)));

            var found = DominantColor.TryGetDominant(pixels, DominantColorSettings.Default, out var color);

            Assert.That(found, Is.True);
            Assert.That(color.b, Is.EqualTo(230));
            Assert.That(color.r, Is.EqualTo(0));
        }

        [Test]
        public void TryGetDominant_GreyMajority_SaturatedHueWins()
        {
            var pixels = Fill(80, new Color32(120, 120, 120, 255));
            pixels.AddRange(Fill(20, new Color32(0, 180, 200, 255)));

            var found = DominantColor.TryGetDominant(pixels, DominantColorSettings.Default, out var color);

            Assert.That(found, Is.True);
            Assert.That(color.b, Is.EqualTo(230));
            Assert.That(color.g, Is.GreaterThan(150));
            Assert.That(color.r, Is.LessThan(20));
        }

        [Test]
        public void TryGetDominant_LargerHueBucketWins()
        {
            var pixels = Fill(60, new Color32(40, 200, 210, 255));
            pixels.AddRange(Fill(30, new Color32(230, 110, 40, 255)));

            var found = DominantColor.TryGetDominant(pixels, DominantColorSettings.Default, out var color);

            Assert.That(found, Is.True);
            Assert.That(color.b, Is.GreaterThanOrEqualTo(color.g));
            Assert.That(color.g, Is.GreaterThan(color.r));
        }

        [Test]
        public void TryGetDominant_TinySaturatedShare_ReturnsFalse()
        {
            var pixels = Fill(1000, new Color32(150, 150, 150, 255));
            pixels.AddRange(Fill(5, new Color32(255, 0, 0, 255)));

            var found = DominantColor.TryGetDominant(pixels, DominantColorSettings.Default, out _);

            Assert.That(found, Is.False);
        }

        private List<Color32> Fill(int count, Color32 color)
        {
            var pixels = new List<Color32>(count);

            for (var index = 0; index < count; index++)
            {
                pixels.Add(color);
            }

            return pixels;
        }
    }
}
