using Features.Wallet.Configs;
using Features.Wallet.Services;
using Shared.Economy;
using UnityEngine;
using Zenject;

namespace Features.Wallet.Installers
{
    public class WalletInstaller : MonoInstaller
    {
        [SerializeField] private SoftCurrencyWalletConfig _softCurrencyWalletConfig;

        public override void InstallBindings()
        {
            Container.Bind<IWallet<Money>>().To<SoftCurrencyWallet>().AsSingle();

            Container.BindInstance(_softCurrencyWalletConfig).AsSingle();
        }
    }
}
