using Features.Settings.Services;
using Kernel.Flow.States;

namespace Kernel.Flow
{
    public class ProgressResetter : IProgressResetter
    {
        private readonly GlobalStateMachine _globalStateMachine;

        public ProgressResetter(GlobalStateMachine globalStateMachine)
        {
            _globalStateMachine = globalStateMachine;
        }

        public void Reset()
        {
            _globalStateMachine.EnterState<ResettingProgressState>();
        }
    }
}
