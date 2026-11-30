using Shared.Economy;

namespace Features.Clicker.Services
{
    public interface IClickerService
    {
        public float HoldInterval { get; }

        public Money Earn();
        public int GetParticlesCount(Money amount);
    }
}
