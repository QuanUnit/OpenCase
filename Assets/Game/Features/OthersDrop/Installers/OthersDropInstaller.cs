using Features.OthersDrop.Configs;
using Features.OthersDrop.Services;
using Features.OthersDrop.UI.Panels;
using Features.OthersDrop.UI.Presenters;
using Shared.UI.PanelPresenters;
using UnityEngine;
using Zenject;

namespace Features.OthersDrop.Installers
{
    public class OthersDropInstaller : MonoInstaller
    {
        [SerializeField] private OthersDropConfig _othersDropConfig;

        public override void InstallBindings()
        {
            Container.BindInstance(_othersDropConfig).AsSingle();
            Container.Bind<IOthersDropGenerator>().To<OthersDropGenerator>().AsSingle();
            Container.BindPanelPresenter<OthersDropBar, OthersDropBarPresenter>();
        }
    }
}
