using System;
using Cysharp.Threading.Tasks;
using Features.GameHub.UI.Panels;
using Features.Saves.Services;
using QCore.StateMachine.States;
using QCore.UISystem.Services;
using UnityEngine;

namespace Kernel.Flow.States
{
    public class ResettingProgressState : State
    {
        private readonly IAutoSaver _autoSaver;
        private readonly ISaveService _saveService;
        private readonly IUIPanelsService _panelsService;

        public ResettingProgressState(IAutoSaver autoSaver, ISaveService saveService, IUIPanelsService panelsService)
        {
            _autoSaver = autoSaver;
            _saveService = saveService;
            _panelsService = panelsService;
        }

        public override async void Enter()
        {
            var reset = await Reset();

            if (reset == true)
            {
                StateMachine.EnterState<CleaningSessionState>();
                return;
            }

            StateMachine.EnterState<PlayingSessionState>();
        }

        public async UniTask<bool> Reset()
        {
            await _autoSaver.Disable();

            try
            {
                await _saveService.Delete();
            }
            catch (Exception exception)
            {
                Debug.LogError($"Progress reset aborted, save delete failed: {exception}");
                return false;
            }

            _panelsService.Close<GameHubPanel>();

            return true;
        }
    }
}
