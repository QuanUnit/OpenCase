using System;
using Shared.Economy;

namespace Features.Inventory.Data
{
    public class SkinRevealRepeat
    {
        public Money Price { get; }

        private readonly Func<bool> _canRepeat;
        private readonly Action _repeat;

        public SkinRevealRepeat(Money price, Func<bool> canRepeat, Action repeat)
        {
            Price = price;
            _canRepeat = canRepeat;
            _repeat = repeat;
        }

        public bool CanRepeat()
        {
            return _canRepeat();
        }

        public void Repeat()
        {
            _repeat();
        }
    }
}
