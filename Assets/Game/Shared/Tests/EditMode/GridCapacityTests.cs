using NUnit.Framework;
using Shared.Tools.Mathematics;

namespace Shared.Tests.EditMode
{
    public class GridCapacityTests
    {
        [Test]
        public void CountFitting_ExactFit_ReturnsCount()
        {
            var result = GridCapacity.CountFitting(640f, 200f, 20f, 0f, 0f);

            Assert.AreEqual(3, result);
        }

        [Test]
        public void CountFitting_WithPadding_SubtractsPadding()
        {
            var result = GridCapacity.CountFitting(640f, 200f, 20f, 16f, 16f);

            Assert.AreEqual(2, result);
        }

        [Test]
        public void CountFitting_LessThanOneCell_ReturnsOne()
        {
            var result = GridCapacity.CountFitting(50f, 200f, 20f, 0f, 0f);

            Assert.AreEqual(1, result);
        }

        [Test]
        public void CountFitting_ZeroAvailable_ReturnsOne()
        {
            var result = GridCapacity.CountFitting(0f, 200f, 20f, 0f, 0f);

            Assert.AreEqual(1, result);
        }

        [Test]
        public void GetCellSize_ThreeColumns_FillsWidth()
        {
            var result = GridCapacity.GetCellSize(668f, 3, 15f, 0f, 0f);

            Assert.AreEqual(212f, result);
        }

        [TestCase(642f, 3)]
        [TestCase(668f, 3)]
        [TestCase(743f, 3)]
        [TestCase(866f, 4)]
        public void CountFitting_PortraitWidths_ReturnsExpectedColumns(float width, int expected)
        {
            var result = GridCapacity.CountFitting(width, 200f, 15f, 0f, 0f);

            Assert.AreEqual(expected, result);
        }
    }
}
