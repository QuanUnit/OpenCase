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
        public void Calculate_PortraitWithFreeSpace_MatchesLandscape()
        {
            var landscape = SlotRevealLayout.Calculate(DesignSlot, 1.18f, 340f, 1900f, SlotRevealMode.Landscape);
            var portrait = SlotRevealLayout.Calculate(DesignSlot, 1.18f, 340f, 967f, SlotRevealMode.Portrait);

            Assert.That(portrait.Size, Is.EqualTo(landscape.Size));
            Assert.That(portrait.MediaWidth, Is.EqualTo(landscape.MediaWidth));
            Assert.That(portrait.Mode, Is.EqualTo(SlotRevealMode.Portrait));
        }

        [Test]
        public void Calculate_PortraitNarrowWindow_WidthLimitedByMaxWidth()
        {
            var size = SlotRevealLayout.Calculate(DesignSlot, 1.18f, 340f, 571f, SlotRevealMode.Portrait);

            Assert.That(size.Size.x, Is.EqualTo(571f).Within(0.01f));
            Assert.That(size.Size.y, Is.EqualTo(259.6f).Within(0.01f));
        }

        [TestCase(SlotRevealMode.Landscape, float.PositiveInfinity)]
        [TestCase(SlotRevealMode.Portrait, 571f)]
        [TestCase(SlotRevealMode.Portrait, 986f)]
        public void Calculate_AnyMode_ShiftKeepsPlateCenterOnSlotCenter(SlotRevealMode mode, float maxWidth)
        {
            var size = SlotRevealLayout.Calculate(DesignSlot, 1.18f, 340f, maxWidth, mode);

            var plateCenter = size.ViewportShift + size.Size.x / 2f;

            Assert.That(plateCenter, Is.EqualTo(DesignSlot.x / 2f).Within(0.01f));
        }
    }
}
