using Features.Clicker.Services;
using Features.Wallet.Services;
using NUnit.Framework;
using Shared.Economy;

namespace Features.Clicker.Tests.EditMode
{
    public class ClickerServiceTests
    {
        private const float Tolerance = 0.0001f;

        private SoftCurrencyWallet CreateWallet(long cents)
        {
            var wallet = new SoftCurrencyWallet();

            if (cents > 0L)
            {
                wallet.Add(new Money(cents));
            }

            return wallet;
        }

        private ClickerService CreateService(SoftCurrencyWallet wallet)
        {
            var config = new ClickerConfigBuilder()
                .WithRewardPerClick(0.01f)
                .WithParticles(4f, 3, 12)
                .Build();

            return new ClickerService(wallet, config);
        }

        [TestCase(0L)]
        [TestCase(200L)]
        [TestCase(500000L)]
        public void Earn_AnyBalance_AddsRewardAndReturnsIt(long cents)
        {
            var wallet = CreateWallet(cents);
            var service = CreateService(wallet);
            var changesCount = 0;
            wallet.Changed += (sender, delta, current) => changesCount++;

            var reward = service.Earn();

            Assert.AreEqual(new Money(1), reward);
            Assert.AreEqual(new Money(cents + 1L), wallet.Current);
            Assert.AreEqual(1, changesCount);
        }

        [Test]
        public void Earn_39TimesFromZero_AffordsPrice039()
        {
            var wallet = CreateWallet(0L);
            var service = CreateService(wallet);

            for (var index = 0; index < 39; index++)
            {
                service.Earn();
            }

            Assert.IsTrue(wallet.IsEnoughForSpend(MoneyMath.FromUnits(0.39f)) == true);
        }

        [Test]
        public void Earn_RepeatedFromZero_AddsOneCentEachTime()
        {
            var wallet = CreateWallet(0L);
            var service = CreateService(wallet);

            for (var index = 1; index <= 300; index++)
            {
                service.Earn();

                Assert.AreEqual(new Money(index), wallet.Current);
            }
        }

        [TestCase(1L, 4)]
        [TestCase(2L, 8)]
        [TestCase(0L, 3)]
        [TestCase(100L, 12)]
        public void GetParticlesCount_ByAmount_ScalesAndClamps(long cents, int expected)
        {
            var service = CreateService(CreateWallet(0L));

            var count = service.GetParticlesCount(new Money(cents));

            Assert.AreEqual(expected, count);
        }

        [Test]
        public void HoldInterval_ReturnsConfigValue()
        {
            var service = CreateService(CreateWallet(0L));

            Assert.AreEqual(0.15f, service.HoldInterval, Tolerance);
        }
    }
}
