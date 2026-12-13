using Kernel.Configs;
using Shared.ContentLoading;
using UnityEngine;
using Zenject;

namespace Kernel.Installers
{
    public class ConfigsInstaller : MonoInstaller
    {
        [SerializeField] private ProjectKernelConfig _projectKernelConfig;
        [SerializeField] private ContentLoadingConfig _contentLoadingConfig;

        public override void InstallBindings()
        {
            BindKernelConfigs();
            BindSharedConfigs();
        }

        private void BindSharedConfigs()
        {
            Container.BindInstance(_contentLoadingConfig).AsSingle();
        }

        private void BindKernelConfigs()
        {
            Container.BindInstance(_projectKernelConfig).AsSingle();
        }
    }
}