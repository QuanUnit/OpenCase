using NUnit.Framework;
using Shared.Tools.UI;

namespace Shared.Tests.EditMode
{
    public class ReelWindowMathTests
    {
        private const float Step = 100f;
        private const int WindowCount = 11;
        private const int ItemsCount = 45;

        [Test]
        public void GetFirstIndex_ZeroScroll_ReturnsZero()
        {
            Assert.AreEqual(0, ReelWindowMath.GetFirstIndex(0f, Step, ItemsCount, WindowCount));
        }

        [Test]
        public void GetFirstIndex_InsideStep_ReturnsFloor()
        {
            Assert.AreEqual(2, ReelWindowMath.GetFirstIndex(250f, Step, ItemsCount, WindowCount));
        }

        [Test]
        public void GetFirstIndex_FloatErrorBelowBoundary_ReturnsBoundary()
        {
            Assert.AreEqual(30, ReelWindowMath.GetFirstIndex(2999.99f, Step, ItemsCount, WindowCount));
        }

        [Test]
        public void GetFirstIndex_NegativeScroll_ClampsToZero()
        {
            Assert.AreEqual(0, ReelWindowMath.GetFirstIndex(-40f, Step, ItemsCount, WindowCount));
        }

        [Test]
        public void GetFirstIndex_BeyondEnd_ClampsToLastWindow()
        {
            Assert.AreEqual(34, ReelWindowMath.GetFirstIndex(10000f, Step, ItemsCount, WindowCount));
        }

        [Test]
        public void GetFirstIndex_DecreasingScroll_ReturnsPreviousIndex()
        {
            Assert.AreEqual(30, ReelWindowMath.GetFirstIndex(3050f, Step, ItemsCount, WindowCount));
            Assert.AreEqual(29, ReelWindowMath.GetFirstIndex(2950f, Step, ItemsCount, WindowCount));
        }

        [Test]
        public void GetFirstIndex_FewerItemsThanWindow_ReturnsZero()
        {
            Assert.AreEqual(0, ReelWindowMath.GetFirstIndex(300f, Step, 5, WindowCount));
        }
    }
}
