using Features.Settings.Services;
using Kernel.Flow;
using Kernel.Services;
using Shared.Lifecycle;
using Shared.ContentLoading;
using Shared.Economy.Stakes;
using Shared.Tools.Clock;
using Shared.Tools.Random;
using Zenject;

namespace Kernel.Installers
{
    public class ProjectInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<GlobalStateMachineFactory>().AsSingle();
            Container.Bind<GlobalStateMachine>().FromMethod(context => context.Container.Resolve<GlobalStateMachineFactory>().Create()).AsSingle();
            Container.Bind<IProgressResetter>().To<ProgressResetter>().AsSingle();
            Container.Bind<IRandomSource>().To<UnityRandomSource>().AsSingle();
            Container.Bind<IStakeNotifier>().To<StakeNotifier>().AsSingle();
            Container.Bind<IRevealGate>().To<RevealGate>().AsSingle();
            Container.Bind<IWallClock>().To<SystemWallClock>().AsSingle();
            Container.Bind<IContentAssetSource>().To<AddressablesContentAssetSource>().AsSingle();
            Container.Bind<IContentSizeEstimator>().To<TextureContentSizeEstimator>().AsSingle();
            Container.Bind<IContentLoader>().To<ContentLoader>().AsSingle();
            Container.Bind<IInitializableService>().To<DOTweenCapacityInitializer>().AsSingle();
        }
    }
}
