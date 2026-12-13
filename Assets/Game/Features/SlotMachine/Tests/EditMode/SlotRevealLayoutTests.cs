using Features.SlotMachine.Data;
using NUnit.Framework;
using UnityEngine;

namespace Features.SlotMachine.Tests.EditMode
{
    public class SlotRevealLayoutTests
    {
        [Test]
        public void Calculate_DesignSlot_GrowsHeightAndAddsInfo()
        {
            var size = SlotRevealLayout.Calculate(new Vector2(268f, 220f), 1.18f, 340f);

            Assert.That(size.Size.y, Is.EqualTo(259.6f).Within(0.01f));
            Assert.That(size.MediaWidth, Is.EqualTo(316.24f).Within(0.01f));
            Assert.That(size.Size.x, Is.EqualTo(656.24f).Within(0.01f));
            Assert.That(size.ViewportShift, Is.EqualTo(-194.12f).Within(0.01f));
        }

        [Test]
        public void Calculate_GrowScaleOne_ShiftEqualsHalfInfo()
        {
            var size = SlotRevealLayout.Calculate(new Vector2(100f, 100f), 1f, 40f);

            Assert.That(size.Size.x, Is.EqualTo(140f).Within(0.01f));
            Assert.That(size.Size.y, Is.EqualTo(100f).Within(0.01f));
            Assert.That(size.ViewportShift, Is.EqualTo(-20f).Within(0.01f));
        }
    }
}
