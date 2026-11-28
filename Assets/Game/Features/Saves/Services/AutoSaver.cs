using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Features.Saves.Configs;
using UnityEngine;
using Zenject;

namespace Features.Saves.Services
{
    public class AutoSaver : IAutoSaver, ILateTickable, IDisposable
    {
        private readonly List<ISaveWriter> _writers;
        private readonly ISaveService _saveService;
        private readonly SaveConfig _config;
        private readonly ISaveClock _clock;

        private bool _isEnabled;
        private bool _isDirty;
        private bool _isWriting;
        private float _lastSaveStart = float.NegativeInfinity;
        private UniTaskCompletionSource _writeFinished;

        public AutoSaver(
            List<ISaveWriter> writers,
            ISaveService saveService,
            SaveConfig config,
            ISaveClock clock)
        {
            _writers = writers;
            _saveService = saveService;
            _config = config;
            _clock = clock;

            for (var index = 0; index < _writers.Count; index++)
            {
                _writers[index].Changed += ChangedHandle;
            }
        }

        public void Enable()
        {
            _isEnabled = true;
            _isDirty = false;
        }

        public async UniTask Disable()
        {
            _isEnabled = false;

            if (_isWriting == true)
            {
                await _writeFinished.Task;
            }
        }

        public void LateTick()
        {
            if (_isEnabled == false)
            {
                return;
            }

            if (_isDirty == false)
            {
                return;
            }

            if (_isWriting == true)
            {
                return;
            }

            var now = _clock.Now;

            if (now - _lastSaveStart < _config.MinInterval)
            {
                return;
            }

            _isDirty = false;
            _isWriting = true;
            _lastSaveStart = now;
            _writeFinished = new UniTaskCompletionSource();

            WriteAsync().Forget();
        }

        public void Dispose()
        {
            for (var index = 0; index < _writers.Count; index++)
            {
                _writers[index].Changed -= ChangedHandle;
            }
        }

        private async UniTaskVoid WriteAsync()
        {
            try
            {
                await _saveService.Save();
            }
            catch (Exception exception)
            {
                Debug.LogError($"Autosave failed: {exception}");
                _isDirty = true;
            }
            finally
            {
                _isWriting = false;
                _writeFinished.TrySetResult();
            }
        }

        private void ChangedHandle()
        {
            _isDirty = true;
        }
    }
}
