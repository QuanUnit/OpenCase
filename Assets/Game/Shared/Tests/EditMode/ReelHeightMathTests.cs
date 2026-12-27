using NUnit.Framework;
using Shared.Tools.UI;

namespace Shared.Tests.EditMode
{
    public class ReelHeightMathTests
    {
        [Test]
        public void GetSlotHeight_EnoughSpace_ReturnsPreferred()
        {
            var height = ReelHeightMath.GetSlotHeight(5, 1000f, 161f, 118f, 13f, 1.055f);

            Assert.That(height, Is.EqualTo(161f).Within(0.0001f));
        }

        [Test]
        public void GetSlotHeight_NotEnoughSpace_SharesAvailableHeight()
        {
            var height = ReelHeightMath.GetSlotHeight(5, 700f, 161f, 118f, 13f, 1.055f);

            Assert.That(height, Is.EqualTo(122.8f).Within(0.1f));
        }

        [Test]
        public void GetSlotHeight_BelowMinimum_ReturnsMinimum()
        {
            var height = ReelHeightMath.GetSlotHeight(5, 400f, 161f, 118f, 13f, 1.055f);

            Assert.That(height, Is.EqualTo(118f).Within(0.0001f));
        }

        [Test]
        public void GetSlotHeight_SingleReel_IgnoresSpacing()
        {
            var height = ReelHeightMath.GetSlotHeight(1, 300f, 277f, 118f, 13f, 1.218f);

            Assert.That(height, Is.EqualTo(300f / 1.218f).Within(0.0001f));
        }
    }
}
