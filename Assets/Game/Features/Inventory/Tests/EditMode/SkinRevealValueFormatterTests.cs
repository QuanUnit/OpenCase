using Features.Inventory.Data;
using NUnit.Framework;
using Shared.Economy;

namespace Features.Inventory.Tests.EditMode
{
    public class SkinRevealValueFormatterTests
    {
        private SkinRevealValueFormatter _formatter;

        [SetUp]
        public void SetUp()
        {
            _formatter = new SkinRevealValueFormatter("{0} SKINS · {1}", "+{0}", "-{0}");
        }

        [Test]
        public void FormatInput_SingleInput_ReturnsMoneyOnly()
        {
            var value = new SkinRevealValue(1, new Money(1559), new Money(2143));

            Assert.AreEqual("15.59 $", _formatter.FormatInput(value));
        }

        [Test]
        public void FormatInput_SeveralInputs_ReturnsCountAndMoney()
        {
            var value = new SkinRevealValue(10, new Money(740), new Money(610));

            Assert.AreEqual("10 SKINS · 7.40 $", _formatter.FormatInput(value));
        }

        [Test]
        public void FormatDelta_ResultHigher_ReturnsGain()
        {
            Assert.AreEqual("+5.84 $", _formatter.FormatDelta(new Money(1559), new Money(2143)));
        }

        [Test]
        public void FormatDelta_ResultLower_ReturnsLossWithoutDoubleSign()
        {
            Assert.AreEqual("-1.30 $", _formatter.FormatDelta(new Money(740), new Money(610)));
        }

        [Test]
        public void FormatDelta_Equal_ReturnsZeroGain()
        {
            Assert.AreEqual("+0.00 $", _formatter.FormatDelta(new Money(500), new Money(500)));
        }

        [Test]
        public void IsLoss_ResultLower_True()
        {
            Assert.AreEqual(true, new SkinRevealValue(1, new Money(740), new Money(610)).IsLoss);
            Assert.AreEqual(false, new SkinRevealValue(1, new Money(610), new Money(610)).IsLoss);
        }
    }
}
