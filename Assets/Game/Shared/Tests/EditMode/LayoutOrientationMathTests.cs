using NUnit.Framework;
using Shared.UI.Layout.Orientation;

namespace Shared.Tests.EditMode
{
    public class LayoutOrientationMathTests
    {
        [TestCase(1920f, 1080f, LayoutOrientation.Landscape)]
        [TestCase(1080f, 1920f, LayoutOrientation.Portrait)]
        [TestCase(1000f, 1000f, LayoutOrientation.Landscape)]
        [TestCase(1000f, 1050f, LayoutOrientation.Portrait)]
        public void Resolve_WindowSize_ReturnsExpected(float width, float height, LayoutOrientation expected)
        {
            var result = LayoutOrientationMath.Resolve(width, height, 1f);

            Assert.AreEqual(expected, result);
        }
    }
}
