using System;
using Features.Saves.Data;
using Features.Wallet.Services;
using Shared.Economy;

namespace Features.Saves.Services.Sections
{
    public class WalletSave : ISaveReader, ISaveWriter, IDisposable
    {
        public event Action<SaveUrgency> Changed;

        private readonly IWallet<Money> _wallet;

        public WalletSave(IWallet<Money> wallet)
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

            data.Wallet.BalanceCents = _wallet.Current.Cents;
        }

        public void Read(GameSaveData data)
        {
            if (data.Wallet == null)
            {
                return;
            }

            if (_wallet.Current > default(Money))
            {
                _wallet.Spend(_wallet.Current);
            }

            var balance = new Money(data.Wallet.BalanceCents);

            if (balance > default(Money))
            {
                _wallet.Add(balance);
            }
        }

        private void WalletChangedHandle(IWallet<Money> sender, Money delta, Money current)
        {
            Changed?.Invoke(SaveUrgency.Regular);
        }
    }
}
