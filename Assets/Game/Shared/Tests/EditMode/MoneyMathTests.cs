using System.Collections.Generic;
using NUnit.Framework;
using Shared.Economy;

namespace Shared.Tests.EditMode
{
    public class MoneyMathTests
    {
        [TestCase(0.3899999f, 39L)]
        [TestCase(1.9999985f, 200L)]
        [TestCase(0.124f, 12L)]
        [TestCase(0.126f, 13L)]
        [TestCase(0.004f, 0L)]
        [TestCase(0f, 0L)]
        [TestCase(-1.235f, -124L)]
        public void FromUnits_Value_ReturnsNearestCent(float units, long expected)
        {
            var result = MoneyMath.FromUnits(units);

            Assert.AreEqual(expected, result.Cents);
        }

        [TestCase(1e20f, long.MaxValue)]
        [TestCase(1e30f, long.MaxValue)]
        [TestCase(float.PositiveInfinity, long.MaxValue)]
        [TestCase(-1e30f, long.MinValue)]
        [TestCase(float.NegativeInfinity, long.MinValue)]
        public void FromUnits_HugeValue_Saturates(float units, long expected)
        {
            var result = MoneyMath.FromUnits(units);

            Assert.AreEqual(expected, result.Cents);
        }

        [Test]
        public void FromUnits_NaN_ReturnsZero()
        {
            var result = MoneyMath.FromUnits(float.NaN);

            Assert.AreEqual(default(Money), result);
        }

        [Test]
        public void MultiplyFloor_FractionalCents_RoundsDown()
        {
            var result = MoneyMath.MultiplyFloor(new Money(4001), 0.8f);

            Assert.AreEqual(3200L, result.Cents);
        }

        [Test]
        public void Sum_Values_ReturnsTotal()
        {
            var result = MoneyMath.Sum(new List<Money>() { new Money(1), new Money(250), new Money(1000) });

            Assert.AreEqual(1251L, result.Cents);
        }

        [Test]
        public void Sum_Empty_ReturnsZero()
        {
            var result = MoneyMath.Sum(new List<Money>());

            Assert.AreEqual(default(Money), result);
        }

        [TestCase(-5L, 0L)]
        [TestCase(50L, 50L)]
        [TestCase(150L, 100L)]
        public void Clamp_Value_StaysInRange(long cents, long expected)
        {
            var result = MoneyMath.Clamp(new Money(cents), default(Money), new Money(100));

            Assert.AreEqual(expected, result.Cents);
        }
    }
}
