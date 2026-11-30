using System;
using System.Collections.Generic;
using Features.Wallet.Services;
using NUnit.Framework;
using Shared.Economy;

namespace Features.Wallet.Tests.EditMode
{
    public class SoftCurrencyWalletTests
    {
        [Test]
        public void Add_PositiveValue_IncreasesCurrency()
        {
            var wallet = new SoftCurrencyWallet();

            wallet.Add(new Money(1000));

            Assert.AreEqual(new Money(1000), wallet.Current);
        }

        [TestCase(0L)]
        [TestCase(-1L)]
        public void Add_NonPositiveValue_Throws(long cents)
        {
            var wallet = new SoftCurrencyWallet();

            Assert.Throws<InvalidOperationException>(() => wallet.Add(new Money(cents)));
        }

        [Test]
        public void Spend_NotEnough_Throws()
        {
            var wallet = new SoftCurrencyWallet();
            wallet.Add(new Money(500));

            Assert.Throws<InvalidOperationException>(() => wallet.Spend(new Money(1000)));
            Assert.AreEqual(new Money(500), wallet.Current);
        }

        [Test]
        public void Spend_ExactBalance_LeavesZero()
        {
            var wallet = new SoftCurrencyWallet();
            wallet.Add(new Money(1));
            wallet.Add(new Money(1233));

            wallet.Spend(new Money(1234));

            Assert.AreEqual(default(Money), wallet.Current);
        }

        [Test]
        public void TrySpend_NotEnough_ReturnsFalseAndKeepsCurrency()
        {
            var wallet = new SoftCurrencyWallet();
            wallet.Add(new Money(500));

            var result = wallet.TrySpend(new Money(1000));

            Assert.IsTrue(result == false);
            Assert.AreEqual(new Money(500), wallet.Current);
        }

        [Test]
        public void TrySpend_Enough_ReturnsTrueAndDecreases()
        {
            var wallet = new SoftCurrencyWallet();
            wallet.Add(new Money(1000));

            var result = wallet.TrySpend(new Money(400));

            Assert.IsTrue(result == true);
            Assert.AreEqual(new Money(600), wallet.Current);
        }

        [Test]
        public void Changed_OnAddAndSpend_PassesDeltaAndCurrent()
        {
            var wallet = new SoftCurrencyWallet();
            var records = new List<(Money Delta, Money Current)>();
            wallet.Changed += (sender, delta, current) => records.Add((delta, current));

            wallet.Add(new Money(1000));
            wallet.Spend(new Money(300));

            Assert.AreEqual(2, records.Count);
            Assert.AreEqual((new Money(1000), new Money(1000)), records[0]);
            Assert.AreEqual((new Money(-300), new Money(700)), records[1]);
        }
    }
}
