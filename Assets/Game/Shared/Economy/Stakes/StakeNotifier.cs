using System;

namespace Shared.Economy.Stakes
{
    public class StakeNotifier : IStakeNotifier
    {
        public event Action<StakeSource, Money, int> Made;

        public void Notify(StakeSource source, Money stake, int count)
        {
            Made?.Invoke(source, stake, count);
        }
    }
}
