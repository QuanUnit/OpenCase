using System;
using Features.Showcase.Configs;
using Features.Showcase.Services;
using Features.Showcase.UI.Panels;
using Features.Showcase.UI.Presenters;
using Shared.UI.PanelPresenters;
using UnityEngine;
using Zenject;

namespace Features.Showcase.Installers
{
    public class ShowcaseInstaller : MonoInstaller
    {
        [SerializeField] private ShowcaseConfig _showcaseConfig;

        public override void InstallBindings()
        {
            Container.BindInstance(_showcaseConfig).AsSingle();
            Container.Bind(typeof(IShowcaseService), typeof(ITickable), typeof(IDisposable)).To<ShowcaseService>().AsSingle();
            Container.BindPanelPresenter<ShowcaseSubPanel, ShowcaseSubPanelPresenter>();
        }
    }
}
