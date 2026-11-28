using Kernel.Flow;
using UnityEngine;
using Zenject;

namespace Kernel.Bootstrap
{
    public class Bootstrapper : MonoBehaviour
    {
        private GlobalStateMachine _stateMachine;

        [Inject]
        public void Construct(GlobalStateMachine stateMachine)
        {
            _stateMachine = stateMachine;
        }

        public void Start()
        {
            _stateMachine.EnterFirstState();
        }
    }
}
