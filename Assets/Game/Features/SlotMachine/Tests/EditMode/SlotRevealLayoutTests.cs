using Features.SlotMachine.Data;
using NUnit.Framework;
using UnityEngine;

namespace Features.SlotMachine.Tests.EditMode
{
    public class SlotRevealLayoutTests
    {
        private static readonly Vector2 DesignSlot = new Vector2(268f, 220f);

        [Test]
        public void Calculate_LandscapeDesignSlot_GrowsHeightAndAddsInfo()
        {
            var size = SlotRevealLayout.Calculate(DesignSlot, 1.18f, 340f, float.PositiveInfinity, SlotRevealMode.Landscape);

            Assert.That(size.Size.y, Is.EqualTo(259.6f).Within(0.01f));
            Assert.That(size.MediaWidth, Is.EqualTo(316.24f).Within(0.01f));
            Assert.That(size.Size.x, Is.EqualTo(656.24f).Within(0.01f));
            Assert.That(size.ViewportShift, Is.EqualTo(-194.12f).Within(0.01f));
            Assert.That(size.Mode, Is.EqualTo(SlotRevealMode.Landscape));
        }

        [Test]
        public void Calculate_LandscapeGrowScaleOne_ShiftEqualsHalfInfo()
        {
            var size = SlotRevealLayout.Calculate(new Vector2(100f, 100f), 1f, 40f, float.PositiveInfinity, SlotRevealMode.Landscape);

            Assert.That(size.Size.x, Is.EqualTo(140f).Within(0.01f));
            Assert.That(size.Size.y, Is.EqualTo(100f).Within(0.01f));
            Assert.That(size.ViewportShift, Is.EqualTo(-20f).Within(0.01f));
        }

        [Test]
        public void Calculate_PortraitSingle_WidthLimitedByMaxWidth()
        {
            var size = SlotRevealLayout.Calculate(DesignSlot, 1.18f, 340f, 571f, SlotRevealMode.PortraitSingle);

            Assert.That(size.Size.y, Is.EqualTo(259.6f).Within(0.01f));
            Assert.That(size.Size.x, Is.EqualTo(571f).Within(0.01f));
            Assert.That(size.MediaWidth, Is.EqualTo(316.24f).Within(0.01f));
            Assert.That(size.Mode, Is.EqualTo(SlotRevealMode.PortraitSingle));
        }

        [Test]
        public void Calculate_PortraitSingleWideWindow_FillsMaxWidth()
        {
            var size = SlotRevealLayout.Calculate(DesignSlot, 1.18f, 340f, 713f, SlotRevealMode.PortraitSingle);

            Assert.That(size.Size.x, Is.EqualTo(713f).Within(0.01f));
            Assert.That(size.Size.y, Is.EqualTo(259.6f).Within(0.01f));
            Assert.That(size.MediaWidth, Is.EqualTo(316.24f).Within(0.01f));
        }

        [Test]
        public void Calculate_PortraitRow_KeepsHeightAndTakesMaxWidth()
        {
            var size = SlotRevealLayout.Calculate(DesignSlot, 1.18f, 340f, 986f, SlotRevealMode.PortraitRow);

            Assert.That(size.Size.y, Is.EqualTo(220f).Within(0.01f));
            Assert.That(size.Size.x, Is.EqualTo(986f).Within(0.01f));
            Assert.That(size.MediaWidth, Is.EqualTo(268f).Within(0.01f));
            Assert.That(size.Mode, Is.EqualTo(SlotRevealMode.PortraitRow));
        }

        [TestCase(SlotRevealMode.Landscape, float.PositiveInfinity)]
        [TestCase(SlotRevealMode.PortraitSingle, 571f)]
        [TestCase(SlotRevealMode.PortraitRow, 986f)]
        public void Calculate_AnyMode_ShiftKeepsPlateCenterOnSlotCenter(SlotRevealMode mode, float maxWidth)
        {
            var size = SlotRevealLayout.Calculate(DesignSlot, 1.18f, 340f, maxWidth, mode);

            var plateCenter = size.ViewportShift + size.Size.x / 2f;

            Assert.That(plateCenter, Is.EqualTo(DesignSlot.x / 2f).Within(0.01f));
        }
    }
}
