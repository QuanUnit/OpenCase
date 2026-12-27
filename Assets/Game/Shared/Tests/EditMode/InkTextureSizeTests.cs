using NUnit.Framework;
using Shared.Tools.Drawing;
using UnityEngine;

namespace Shared.Tests.EditMode
{
    public class InkTextureSizeTests
    {
        private const float Tolerance = 0.01f;

        [Test]
        public void Fit_WideAspect_ReturnsExactSize()
        {
            Assert.AreEqual(new Vector2Int(768, 192), InkTextureSize.Fit(147456, 4f));
        }

        [Test]
        public void Fit_SquareAspect_ReturnsExactSize()
        {
            Assert.AreEqual(new Vector2Int(384, 384), InkTextureSize.Fit(147456, 1f));
        }

        [Test]
        public void Fit_FractionalAspect_KeepsAreaAndProportions()
        {
            var size = InkTextureSize.Fit(147456, 1.32f);

            Assert.AreEqual(147456f, size.x * size.y, 147456f * Tolerance);
            Assert.AreEqual(1.32f, (float)size.x / size.y, 1.32f * Tolerance);
        }
    }
}
