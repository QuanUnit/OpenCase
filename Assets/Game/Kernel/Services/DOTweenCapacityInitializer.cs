using DG.Tweening;
using Kernel.Configs;
using Shared.Lifecycle;

namespace Kernel.Services
{
    public class DOTweenCapacityInitializer : IInitializableService
    {
        private readonly ProjectKernelConfig _config;

        public DOTweenCapacityInitializer(ProjectKernelConfig config)
        {
            _config = config;
        }

        public void Init()
        {
            DOTween.SetTweensCapacity(_config.TweenersCapacity, _config.SequencesCapacity);
        }
    }
}
