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
    }
}
