using Features.Saves.Services;
using QCore.StateMachine.States;

namespace Kernel.Flow.States
{
    public class PlayingSessionState : State
    {
        private readonly IAutoSaver _autoSaver;

        public PlayingSessionState(IAutoSaver autoSaver)
        {
            _autoSaver = autoSaver;
        }

        public override void Enter()
        {
            _autoSaver.Enable();
        }
    }
}
