using Features.Saves.Data;
using Features.Saves.Services.Sections;
using Features.Wallet.Services;
using NUnit.Framework;
using Shared.Economy;

namespace Features.Saves.Tests.EditMode
{
    public class WalletSaveTests
    {
        private SoftCurrencyWallet _wallet;
        private WalletSave _save;

        [SetUp]
        public void SetUp()
        {
            _wallet = new SoftCurrencyWallet();
            _save = new WalletSave(_wallet);
        }

        [TearDown]
        public void TearDown()
        {
            _save.Dispose();
        }

        [Test]
        public void Write_StoresBalance()
        {
            _wallet.Add(new Money(1250));
            var data = new GameSaveData();

            _save.Write(data);

            Assert.AreEqual(1250L, data.Wallet.BalanceCents);
        }

        [Test]
        public void WriteThenRead_Cents_RoundTripsExactly()
        {
            _wallet.Add(new Money(12345));
            var data = new GameSaveData();
            _save.Write(data);
            var restoredWallet = new SoftCurrencyWallet();
            var restoredSave = new WalletSave(restoredWallet);

            restoredSave.Read(data);
            restoredSave.Dispose();

            Assert.AreEqual(new Money(12345), restoredWallet.Current);
        }

        [Test]
        public void Read_ReplacesBalance()
        {
            _wallet.Add(new Money(10000));
            var data = new GameSaveData { Wallet = new WalletSaveData { BalanceCents = 700 } };

            _save.Read(data);

            Assert.AreEqual(new Money(700), _wallet.Current);
        }

        [Test]
        public void Read_ZeroBalance_LeavesZero()
        {
            _wallet.Add(new Money(10000));
            var data = new GameSaveData { Wallet = new WalletSaveData { BalanceCents = 0 } };

            Assert.DoesNotThrow(() => _save.Read(data));

            Assert.AreEqual(default(Money), _wallet.Current);
        }

        [Test]
        public void Read_CurrentZero_SetsBalance()
        {
            var data = new GameSaveData { Wallet = new WalletSaveData { BalanceCents = 500 } };

            _save.Read(data);

            Assert.AreEqual(new Money(500), _wallet.Current);
        }

        [Test]
        public void Read_NullSection_DoesNotTouchWallet()
        {
            _wallet.Add(new Money(10000));
            var data = new GameSaveData { Wallet = null };

            _save.Read(data);

            Assert.AreEqual(new Money(10000), _wallet.Current);
        }

        [Test]
        public void WalletChange_RaisesChanged()
        {
            var count = 0;
            _save.Changed += urgency => count++;

            _wallet.Add(new Money(100));

            Assert.AreEqual(1, count);
        }
    }
}
