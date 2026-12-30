using System;

namespace Shared.Economy.Stakes
{
    public interface IStakeNotifier
    {
        public event Action<StakeSource, Money, int> Made;

        public void Notify(StakeSource source, Money stake, int count);
    }
}
