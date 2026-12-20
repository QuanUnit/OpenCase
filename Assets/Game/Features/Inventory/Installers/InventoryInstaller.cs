using System;
using Features.Inventory.Configs;
using Features.Inventory.Services;
using Features.Inventory.UI.Panels;
using Features.Inventory.UI.Presenters;
using Shared.UI.PanelPresenters;
using UnityEngine;
using Zenject;

namespace Features.Inventory.Installers
{
    public class InventoryInstaller : MonoInstaller
    {
        [SerializeField] private SkinRevealConfig _skinRevealConfig;

        public override void InstallBindings()
        {
            Container.BindInstance(_skinRevealConfig).AsSingle();

            Container.Bind<IInventoryService>().To<InventoryService>().AsSingle();
            Container.Bind(typeof(ISkinLockService), typeof(IDisposable)).To<SkinLockService>().AsSingle();
            Container.Bind<ISkinSellService>().To<SkinSellService>().AsSingle();
            Container.Bind<ISkinCardDataFactory>().To<SkinCardDataFactory>().AsSingle();
            Container.Bind<ISkinRevealNotifier>().To<SkinRevealNotifier>().AsSingle();

            Container.BindPanelPresenter<InventorySubPanel, InventorySubPanelPresenter>();
            Container.BindPanelPresenter<SkinDetailsPopup, SkinDetailsPopupPresenter>();
            Container.BindPanelPresenter<SkinRevealPanel, SkinRevealPanelPresenter>();
        }
    }
}
