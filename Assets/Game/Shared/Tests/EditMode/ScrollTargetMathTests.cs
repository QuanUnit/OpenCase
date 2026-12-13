using NUnit.Framework;
using Shared.Tools.UI;

namespace Shared.Tests.EditMode
{
    public class ScrollTargetMathTests
    {
        [Test]
        public void GetTopToShow_BlockFitsAboveInset_ReturnsZero()
        {
            Assert.That(ScrollTargetMath.GetTopToShow(176f, 268f, 984f, 120f, 24f), Is.EqualTo(0f));
        }

        [Test]
        public void GetTopToShow_BlockDoesNotFit_ReturnsBlockTopMinusMargin()
        {
            Assert.That(ScrollTargetMath.GetTopToShow(176f, 800f, 984f, 120f, 24f), Is.EqualTo(152f));
        }

        [Test]
        public void GetTopToShow_MarginBiggerThanTop_ClampsToZero()
        {
            Assert.That(ScrollTargetMath.GetTopToShow(10f, 2000f, 984f, 120f, 24f), Is.EqualTo(0f));
        }
    }
}
