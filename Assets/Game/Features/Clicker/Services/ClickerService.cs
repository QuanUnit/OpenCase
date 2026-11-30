using Features.Clicker.Configs;
using Features.Wallet.Services;
using Shared.Economy;
using UnityEngine;

namespace Features.Clicker.Services
{
    public class ClickerService : IClickerService
    {
        private readonly IWallet<Money> _wallet;
        private readonly ClickerConfig _clickerConfig;

        public float HoldInterval => _clickerConfig.HoldInterval;

        public ClickerService(IWallet<Money> wallet, ClickerConfig clickerConfig)
        {
            _wallet = wallet;
            _clickerConfig = clickerConfig;
        }

        public Money Earn()
        {
            var reward = MoneyMath.FromUnits(_clickerConfig.RewardPerClick);

            if (reward <= default(Money))
            {
                return default(Money);
            }

            _wallet.Add(reward);

            return reward;
        }

        public int GetParticlesCount(Money amount)
        {
            var count = Mathf.RoundToInt(amount.Cents * _clickerConfig.ParticlesPerCent);

            return Mathf.Clamp(count, _clickerConfig.MinParticles, _clickerConfig.MaxParticles);
        }
    }
}
