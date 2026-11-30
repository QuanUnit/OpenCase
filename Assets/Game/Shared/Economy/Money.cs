using System;
using System.Globalization;

namespace Shared.Economy
{
    public readonly struct Money : IResource<Money>
    {
        public long Cents { get; }

        public bool IsPositive => Cents > 0L;

        public Money(long cents)
        {
            Cents = cents;
        }

        public float ToUnits()
        {
            return (float)((decimal)Cents / MoneyMath.CentsPerUnit);
        }

        public Money Add(Money other)
        {
            return new Money(Cents + other.Cents);
        }

        public Money Subtract(Money other)
        {
            return new Money(Cents - other.Cents);
        }

        public bool Equals(Money other)
        {
            return Cents == other.Cents;
        }

        public override bool Equals(object other)
        {
            return other is Money money && Equals(money) == true;
        }

        public override int GetHashCode()
        {
            return Cents.GetHashCode();
        }

        public int CompareTo(Money other)
        {
            return Cents.CompareTo(other.Cents);
        }

        public override string ToString()
        {
            return ((decimal)Cents / MoneyMath.CentsPerUnit).ToString(CultureInfo.InvariantCulture);
        }

        public static Money operator +(Money left, Money right)
        {
            return left.Add(right);
        }

        public static Money operator -(Money left, Money right)
        {
            return left.Subtract(right);
        }

        public static Money operator *(Money money, float multiplier)
        {
            var cents = Math.Round(money.Cents * (decimal)multiplier, MidpointRounding.AwayFromZero);

            return new Money((long)cents);
        }

        public static bool operator ==(Money left, Money right)
        {
            return left.Cents == right.Cents;
        }

        public static bool operator !=(Money left, Money right)
        {
            return left.Cents != right.Cents;
        }

        public static bool operator <(Money left, Money right)
        {
            return left.Cents < right.Cents;
        }

        public static bool operator >(Money left, Money right)
        {
            return left.Cents > right.Cents;
        }

        public static bool operator <=(Money left, Money right)
        {
            return left.Cents <= right.Cents;
        }

        public static bool operator >=(Money left, Money right)
        {
            return left.Cents >= right.Cents;
        }
    }
}
