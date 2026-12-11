using UnityEngine;

namespace Kernel.Configs
{
    [CreateAssetMenu(menuName = "Configs/Kernel/" + nameof(ProjectKernelConfig), fileName = nameof(ProjectKernelConfig))]
    public class ProjectKernelConfig : ScriptableObject
    {
        public string MainSceneName => _mainSceneName;
        public int TweenersCapacity => _tweenersCapacity;
        public int SequencesCapacity => _sequencesCapacity;

        [SerializeField] private string _mainSceneName;
        [SerializeField, Min(1)] private int _tweenersCapacity = 800;
        [SerializeField, Min(1)] private int _sequencesCapacity = 400;
    }
}