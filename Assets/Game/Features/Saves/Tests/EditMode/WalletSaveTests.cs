using Features.Saves.Data;
using Features.Saves.Services.Sections;
using Features.Wallet.Services;
using NUnit.Framework;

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
            _wallet.Add(12.5f);
            var data = new GameSaveData();

            _save.Write(data);

            Assert.AreEqual(12.5f, data.Wallet.Balance);
        }

        [Test]
        public void Read_ReplacesBalance()
        {
            _wallet.Add(100f);
            var data = new GameSaveData { Wallet = new WalletSaveData { Balance = 7f } };

            _save.Read(data);

            Assert.AreEqual(7f, _wallet.Currency);
        }

        [Test]
        public void Read_ZeroBalance_LeavesZero()
        {
            _wallet.Add(100f);
            var data = new GameSaveData { Wallet = new WalletSaveData { Balance = 0f } };

            Assert.DoesNotThrow(() => _save.Read(data));

            Assert.AreEqual(0f, _wallet.Currency);
        }

        [Test]
        public void Read_CurrentZero_SetsBalance()
        {
            var data = new GameSaveData { Wallet = new WalletSaveData { Balance = 5f } };

            _save.Read(data);

            Assert.AreEqual(5f, _wallet.Currency);
        }

        [Test]
        public void Read_NullSection_DoesNotTouchWallet()
        {
            _wallet.Add(100f);
            var data = new GameSaveData { Wallet = null };

            _save.Read(data);

            Assert.AreEqual(100f, _wallet.Currency);
        }

        [Test]
        public void WalletChange_RaisesChanged()
        {
            var count = 0;
            _save.Changed += () => count++;

            _wallet.Add(1f);

            Assert.AreEqual(1, count);
        }
    }
}
