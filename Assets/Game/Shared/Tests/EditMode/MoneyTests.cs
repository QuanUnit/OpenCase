using NUnit.Framework;
using Shared.Economy;

namespace Shared.Tests.EditMode
{
    public class MoneyTests
    {
        [Test]
        public void FromUnits_123_455_RoundsTo12346Cents()
        {
            var money = MoneyMath.FromUnits(123.455f);

            Assert.AreEqual(12346L, money.Cents);
        }

        [TestCase(1000L, 1.5f, 1500L)]
        [TestCase(333L, 1.1f, 366L)]
        [TestCase(5L, 0.5f, 3L)]
        [TestCase(1999L, 0.8f, 1599L)]
        public void Multiply_ByMultiplier_RoundsToCent(long cents, float multiplier, long expected)
        {
            var result = new Money(cents) * multiplier;

            Assert.AreEqual(expected, result.Cents);
        }

        [Test]
        public void Add_LargeBalance_KeepsCentPrecision()
        {
            var result = new Money(100_000_000_00) + new Money(1);

            Assert.AreEqual(10_000_000_001L, result.Cents);
        }

        [Test]
        public void Ratio_HalfPrice_ReturnsHalf()
        {
            var ratio = MoneyMath.Ratio(new Money(1250), new Money(2500));

            Assert.AreEqual(0.5d, ratio);
        }

        [Test]
        public void Subtract_Values_ReturnsDifference()
        {
            var result = new Money(1000) - new Money(1);

            Assert.AreEqual(999L, result.Cents);
        }

        [Test]
        public void Compare_DifferentValues_OrdersByCents()
        {
            var smaller = new Money(10);
            var larger = new Money(11);

            Assert.IsTrue(smaller < larger);
            Assert.IsTrue(larger > smaller);
            Assert.IsTrue(smaller <= new Money(10));
            Assert.IsTrue(larger >= new Money(11));
            Assert.IsTrue(smaller != larger);
            Assert.IsTrue(smaller == new Money(10));
            Assert.AreEqual(-1, smaller.CompareTo(larger));
        }

        [Test]
        public void ToUnits_Cents_ReturnsUnits()
        {
            Assert.AreEqual(123.45f, new Money(12345).ToUnits());
        }

        [Test]
        public void Add_Resource_ReturnsSum()
        {
            var result = new Money(250).Add(new Money(1));

            Assert.AreEqual(new Money(251), result);
        }

        [Test]
        public void Subtract_Resource_ReturnsDifference()
        {
            var result = new Money(250).Subtract(new Money(300));

            Assert.AreEqual(new Money(-50), result);
        }

        [TestCase(1L, true)]
        [TestCase(0L, false)]
        [TestCase(-1L, false)]
        public void IsPositive_Cents_ReturnsExpected(long cents, bool expected)
        {
            Assert.AreEqual(expected, new Money(cents).IsPositive);
        }

        [Test]
        public void Default_IsZero()
        {
            Assert.AreEqual(0L, default(Money).Cents);
        }
    }
}
