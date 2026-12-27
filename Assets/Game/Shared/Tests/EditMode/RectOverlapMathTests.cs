using NUnit.Framework;
using Shared.Tools.UI;

namespace Shared.Tests.EditMode
{
    public class RectOverlapMathTests
    {
        [TestCase(10f, 20f, true)]
        [TestCase(90f, 120f, true)]
        [TestCase(-20f, 5f, true)]
        [TestCase(100f, 130f, false)]
        [TestCase(-30f, 0f, false)]
        public void IsOverlapping_Segment_ReturnsVisibility(float minimum, float maximum, bool expected)
        {
            Assert.AreEqual(expected, RectOverlapMath.IsOverlapping(minimum, maximum, 0f, 100f));
        }
    }
}
