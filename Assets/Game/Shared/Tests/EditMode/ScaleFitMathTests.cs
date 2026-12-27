using NUnit.Framework;
using Shared.Tools.UI;
using UnityEngine;

namespace Shared.Tests.EditMode
{
    public class ScaleFitMathTests
    {
        [Test]
        public void Fit_NoOverflow_KeepsScale()
        {
            var scale = ScaleFitMath.Fit(1.3f, new Vector2(400f, 540f), new Vector2(-80f, -10f));

            Assert.AreEqual(1.3f, scale, 0.0001f);
        }

        [Test]
        public void Fit_HeightOverflow_ShrinksByHeight()
        {
            var scale = ScaleFitMath.Fit(1.3f, new Vector2(400f, 540f), new Vector2(-80f, 54f));

            Assert.AreEqual(1.2f, scale, 0.0001f);
        }

        [Test]
        public void Fit_BothOverflow_UsesLargerShrink()
        {
            var scale = ScaleFitMath.Fit(1.3f, new Vector2(400f, 540f), new Vector2(200f, 54f));

            Assert.AreEqual(0.8f, scale, 0.0001f);
        }

        [Test]
        public void Fit_OverflowBiggerThanContent_ReturnsZero()
        {
            var scale = ScaleFitMath.Fit(1f, new Vector2(400f, 540f), new Vector2(0f, 1000f));

            Assert.AreEqual(0f, scale, 0.0001f);
        }
    }
}
