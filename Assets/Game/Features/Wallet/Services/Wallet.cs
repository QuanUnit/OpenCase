using System;
using Shared.Economy;

namespace Features.Wallet.Services
{
    public abstract class Wallet<TResource> : IWallet<TResource> where TResource : struct, IResource<TResource>
    {
        public event WalletTransactionAction<TResource> Changed;
        
        public TResource Current { get; private set; }
        
        public void Add(TResource value)
        {
            ValidateAndThrowIfNotPositive(value);

            Current = Current.Add(value);
            Changed?.Invoke(this, value, Current);
        }

        public void Spend(TResource value)
        {
            ValidateAndThrowIfNotPositive(value);

            if (IsEnoughForSpend(value) == false)
            {
                throw new InvalidOperationException("Not enough resource");
            }
            
            Withdraw(value);
        }

        public bool TrySpend(TResource value)
        {
            ValidateAndThrowIfNotPositive(value);

            if (IsEnoughForSpend(value) == false)
            {
                return false;
            }
            
            Withdraw(value);

            return true;
        }

        public bool IsEnoughForSpend(TResource value)
        {
            return Current.CompareTo(value) >= 0;
        }

        private void Withdraw(TResource value)
        {
            Current = Current.Subtract(value);
            Changed?.Invoke(this, default(TResource).Subtract(value), Current);
        }
        
        private void ValidateAndThrowIfNotPositive(TResource value)
        {
            if (value.IsPositive == false)
            {
                throw new InvalidOperationException("Value is invalid");
            }
        }
    }
}
