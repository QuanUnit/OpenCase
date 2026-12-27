using NUnit.Framework;
using Shared.Tools.UI;

namespace Shared.Tests.EditMode
{
    public class TextTrackingMathTests
    {
        [Test]
        public void GetFontSize_Fits_ReturnsMaximum()
        {
            Assert.AreEqual(64f, TextTrackingMath.GetFontSize(40f, 64f, 500f, 600f), 0.001f);
        }

        [Test]
        public void GetFontSize_TooWide_ScalesByWidth()
        {
            Assert.AreEqual(48f, TextTrackingMath.GetFontSize(40f, 64f, 800f, 600f), 0.001f);
        }

        [Test]
        public void GetFontSize_FarTooWide_StopsAtMinimum()
        {
            Assert.AreEqual(40f, TextTrackingMath.GetFontSize(40f, 64f, 2000f, 600f), 0.001f);
        }

        [Test]
        public void GetStartSpacing_Fits_ReturnsFrom()
        {
            Assert.AreEqual(40f, TextTrackingMath.GetStartSpacing(40f, 6f, 590f, 500f, 600f), 0.001f);
        }

        [Test]
        public void GetStartSpacing_TooWide_LimitsToAvailableWidth()
        {
            Assert.AreEqual(23f, TextTrackingMath.GetStartSpacing(40f, 6f, 700f, 500f, 600f), 0.001f);
        }

        [Test]
        public void GetStartSpacing_NoRoom_ReturnsTo()
        {
            Assert.AreEqual(6f, TextTrackingMath.GetStartSpacing(40f, 6f, 900f, 700f, 600f), 0.001f);
        }
    }
}
