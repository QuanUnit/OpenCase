using System;
using Features.Saves.Data;
using Features.Wallet.Services;

namespace Features.Saves.Services.Sections
{
    public class WalletSave : ISaveReader, ISaveWriter, IDisposable
    {
        public event Action Changed;

        private readonly SoftCurrencyWallet _wallet;

        public WalletSave(SoftCurrencyWallet wallet)
        {
            _wallet = wallet;
            _wallet.Changed += WalletChangedHandle;
        }

        public void Dispose()
        {
            _wallet.Changed -= WalletChangedHandle;
        }

        public void Write(GameSaveData data)
        {
            if (data.Wallet == null)
            {
                data.Wallet = new WalletSaveData();
            }

            data.Wallet.Balance = _wallet.Currency;
        }

        public void Read(GameSaveData data)
        {
            if (data.Wallet == null)
            {
                return;
            }

            if (_wallet.Currency > 0f)
            {
                _wallet.Spend(_wallet.Currency);
            }

            if (data.Wallet.Balance > 0f)
            {
                _wallet.Add(data.Wallet.Balance);
            }
        }

        private void WalletChangedHandle(IWallet sender, float delta, float current)
        {
            Changed?.Invoke();
        }
    }
}
