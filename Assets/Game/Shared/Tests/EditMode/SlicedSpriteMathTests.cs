using NUnit.Framework;
using Shared.Tools.UI;
using UnityEngine;

namespace Shared.Tests.EditMode
{
    public class SlicedSpriteMathTests
    {
        [Test]
        public void GetMinimumMultiplier_PillBorder32Height40_Returns1Point6()
        {
            var result = SlicedSpriteMath.GetMinimumMultiplier(new Vector4(32f, 32f, 32f, 32f), new Vector2(200f, 40f));

            Assert.AreEqual(1.6f, result, 0.0001f);
        }

        [Test]
        public void GetMinimumMultiplier_BigEnough_Returns1()
        {
            var result = SlicedSpriteMath.GetMinimumMultiplier(new Vector4(16f, 16f, 16f, 16f), new Vector2(200f, 200f));

            Assert.AreEqual(1f, result, 0.0001f);
        }

        [Test]
        public void IsDistorted_Strip4pxWithPill_ReturnsTrue()
        {
            var result = SlicedSpriteMath.IsDistorted(new Vector4(32f, 32f, 32f, 32f), new Vector2(152f, 4f), 1f);

            Assert.IsTrue(result);
        }

        [Test]
        public void IsDistorted_MultiplierRaised_ReturnsFalse()
        {
            var result = SlicedSpriteMath.IsDistorted(new Vector4(32f, 32f, 32f, 32f), new Vector2(200f, 40f), 1.6f);

            Assert.IsFalse(result);
        }

        [Test]
        public void GetMinimumMultiplier_ZeroSize_Returns1()
        {
            var result = SlicedSpriteMath.GetMinimumMultiplier(new Vector4(32f, 32f, 32f, 32f), new Vector2(0f, 40f));

            Assert.AreEqual(1f, result, 0.0001f);
        }

        [Test]
        public void IsDistorted_ZeroSize_ReturnsFalse()
        {
            var result = SlicedSpriteMath.IsDistorted(new Vector4(32f, 32f, 32f, 32f), new Vector2(24f, 0f), 1f);

            Assert.IsFalse(result);
        }

        [Test]
        public void IsDistorted_ExactBoundary_ReturnsFalse()
        {
            var result = SlicedSpriteMath.IsDistorted(new Vector4(32f, 32f, 32f, 32f), new Vector2(64f, 64f), 1f);

            Assert.IsFalse(result);
        }

        [Test]
        public void IsDistorted_ZeroMultiplier_UsesMinimumInsteadOfDividingByZero()
        {
            var result = SlicedSpriteMath.IsDistorted(new Vector4(1f, 1f, 1f, 1f), new Vector2(1000f, 1000f), 0f);

            Assert.IsFalse(result);
        }

        [Test]
        public void ScaleBorder_SpritePixelsPerUnit200_HalvesBorder()
        {
            var result = SlicedSpriteMath.ScaleBorder(new Vector4(32f, 16f, 32f, 16f), 200f, 100f);

            Assert.AreEqual(new Vector4(16f, 8f, 16f, 8f), result);
        }

        [Test]
        public void RoundUpMultiplier_Fraction_RoundsUpToTwoDecimals()
        {
            var result = SlicedSpriteMath.RoundUpMultiplier(1.4545f);

            Assert.AreEqual(1.46f, result, 0.00001f);
        }

        [Test]
        public void RoundUpMultiplier_ExactTwoDecimals_Unchanged()
        {
            var result = SlicedSpriteMath.RoundUpMultiplier(1.6f);

            Assert.AreEqual(1.6f, result, 0.00001f);
        }

        [Test]
        public void IsDistorted_RoundedUpRequiredMultiplier_ReturnsFalse()
        {
            var border = new Vector4(32f, 32f, 32f, 32f);
            var size = new Vector2(147.51f, 44f);
            var required = SlicedSpriteMath.RoundUpMultiplier(SlicedSpriteMath.GetMinimumMultiplier(border, size));

            Assert.IsFalse(SlicedSpriteMath.IsDistorted(border, size, required));
        }
    }
}
