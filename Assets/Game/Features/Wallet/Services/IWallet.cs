using Shared.Economy;

namespace Features.Wallet.Services
{
    public interface IWallet<TResource> where TResource : struct, IResource<TResource>
    {
        public event WalletTransactionAction<TResource> Changed;
        
        public TResource Current { get; }

        public void Add(TResource value);
        public void Spend(TResource value);
        public bool TrySpend(TResource value);
        public bool IsEnoughForSpend(TResource value);
    }

    public delegate void WalletTransactionAction<TResource>(IWallet<TResource> sender, TResource delta, TResource current) where TResource : struct, IResource<TResource>;
}
