using Features.Cases.Services;
using Features.Cases.Configs;
using Features.Cases.UI.Panels;
using Features.Cases.UI.Presenters;
using Shared.Lifecycle;
using Shared.UI.PanelPresenters;
using UnityEngine;
using Zenject;

namespace Features.Cases.Installers
{
    public class CasesInstaller : MonoInstaller
    {
        [SerializeField] private AllCasesConfig _allCasesConfig;
        [SerializeField] private CaseSpinConfig _caseSpinConfig;

        public override void InstallBindings()
        {
            Container.BindInstance(_allCasesConfig).AsSingle();
            Container.BindInstance(_caseSpinConfig).AsSingle();

            Container.Bind(typeof(ICasesDatabaseService), typeof(IInitializableService)).To<CasesDatabaseService>().AsSingle();

            Container.Bind<IFreeCaseOpeningsService>().To<FreeCaseOpeningsService>().AsSingle();
            Container.Bind<ICaseOpeningService>().To<CaseOpeningService>().AsSingle();

            Container.BindPanelPresenter<CasesSubPanel, CasesSubPanelPresenter>();
            Container.BindPanelPresenter<CaseSpinSubPanel, CaseSpinSubPanelPresenter>();
        }
    }
}
