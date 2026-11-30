using System;
using System.Collections.Generic;

namespace Shared.Economy
{
    public static class MoneyMath
    {
        public const int MoneyDecimals = 2;

        public static readonly long CentsPerUnit = CalculateCentsPerUnit();

        public static Money FromUnits(float units)
        {
            if (float.IsNaN(units) == true)
            {
                return default(Money);
            }

            var approximateCents = (double)units * CentsPerUnit;

            if (approximateCents >= long.MaxValue)
            {
                return new Money(long.MaxValue);
            }

            if (approximateCents <= long.MinValue)
            {
                return new Money(long.MinValue);
            }

            var cents = Math.Round((decimal)units * CentsPerUnit, MidpointRounding.AwayFromZero);

            return new Money((long)cents);
        }

        public static double Ratio(Money numerator, Money denominator)
        {
            return (double)numerator.Cents / denominator.Cents;
        }

        public static Money MultiplyFloor(Money money, float multiplier)
        {
            var cents = Math.Floor(money.Cents * (decimal)multiplier);

            return new Money((long)cents);
        }

        public static Money Sum(IEnumerable<Money> values)
        {
            var total = default(Money);

            foreach (var value in values)
            {
                total += value;
            }

            return total;
        }

        public static Money Min(Money first, Money second)
        {
            return first <= second ? first : second;
        }

        public static Money Max(Money first, Money second)
        {
            return first >= second ? first : second;
        }

        public static Money Clamp(Money value, Money min, Money max)
        {
            return Min(Max(value, min), max);
        }

        private static long CalculateCentsPerUnit()
        {
            var result = 1L;

            for (var index = 0; index < MoneyDecimals; index++)
            {
                result *= 10L;
            }

            return result;
        }
    }
}
