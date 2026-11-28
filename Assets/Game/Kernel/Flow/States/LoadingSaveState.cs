using System;
using Cysharp.Threading.Tasks;
using Features.Saves.Services;
using QCore.StateMachine.States;
using UnityEngine;

namespace Kernel.Flow.States
{
    public class LoadingSaveState : State
    {
        private readonly ISaveService _saveService;

        public LoadingSaveState(ISaveService saveService)
        {
            _saveService = saveService;
        }

        public override async void Enter()
        {
            var loaded = await LoadSave();

            if (loaded == true)
            {
                StateMachine.EnterState<LoadingAssetsState>();
                return;
            }

            StateMachine.EnterState<SettingPersistentWithoutSaveState>();
        }

        public async UniTask<bool> LoadSave()
        {
            var data = await _saveService.Load();

            if (data == null)
            {
                return false;
            }

            try
            {
                _saveService.Apply(data);
            }
            catch (Exception exception)
            {
                Debug.LogError($"Save apply failed, starting as new player: {exception}");
                return false;
            }

            return true;
        }
    }
}
