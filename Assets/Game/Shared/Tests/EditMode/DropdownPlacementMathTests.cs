using NUnit.Framework;
using Shared.Tools.UI;
using UnityEngine;

namespace Shared.Tests.EditMode
{
    public class DropdownPlacementMathTests
    {
        private readonly Rect _area = new Rect(10f, 10f, 700f, 1000f);

        [Test]
        public void GetOffset_FitsBelow_ReturnsZero()
        {
            var offset = DropdownPlacementMath.GetOffset(new Rect(100f, 200f, 260f, 400f), new Rect(100f, 608f, 260f, 70f), _area);

            Assert.That(offset, Is.EqualTo(Vector2.zero));
        }

        [Test]
        public void GetOffset_OverflowsBelowAndFitsAbove_OpensUpwardsWithSameGap()
        {
            var offset = DropdownPlacementMath.GetOffset(new Rect(100f, -108f, 260f, 400f), new Rect(100f, 300f, 260f, 70f), _area);

            Assert.That(offset, Is.EqualTo(new Vector2(0f, 486f)));
        }

        [Test]
        public void GetOffset_FitsNeitherBelowNorAbove_ShiftsUpToTheBottomEdge()
        {
            var offset = DropdownPlacementMath.GetOffset(new Rect(100f, -108f, 260f, 700f), new Rect(100f, 600f, 260f, 70f), _area);

            Assert.That(offset, Is.EqualTo(new Vector2(0f, 118f)));
        }

        [Test]
        public void GetOffset_TallerThanArea_KeepsTheTopVisible()
        {
            var offset = DropdownPlacementMath.GetOffset(new Rect(100f, -708f, 260f, 1300f), new Rect(100f, 600f, 260f, 70f), _area);

            Assert.That(offset, Is.EqualTo(new Vector2(0f, 418f)));
        }

        [Test]
        public void GetOffset_AboveTheArea_ShiftsDown()
        {
            var offset = DropdownPlacementMath.GetOffset(new Rect(100f, 700f, 260f, 400f), new Rect(100f, 1108f, 260f, 70f), _area);

            Assert.That(offset, Is.EqualTo(new Vector2(0f, -90f)));
        }

        [Test]
        public void GetOffset_OverflowsRight_ShiftsLeft()
        {
            var offset = DropdownPlacementMath.GetOffset(new Rect(550f, 200f, 260f, 400f), new Rect(550f, 608f, 100f, 70f), _area);

            Assert.That(offset, Is.EqualTo(new Vector2(-100f, 0f)));
        }

        [Test]
        public void GetOffset_OverflowsLeft_ShiftsRight()
        {
            var offset = DropdownPlacementMath.GetOffset(new Rect(-40f, 200f, 260f, 400f), new Rect(0f, 608f, 100f, 70f), _area);

            Assert.That(offset, Is.EqualTo(new Vector2(50f, 0f)));
        }
    }
}
