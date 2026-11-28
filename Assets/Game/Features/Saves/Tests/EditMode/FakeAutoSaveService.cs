using System;
using Cysharp.Threading.Tasks;
using Features.Saves.Data;
using Features.Saves.Services;

namespace Features.Saves.Tests.EditMode
{
    public class FakeAutoSaveService : ISaveService
    {
        private UniTaskCompletionSource _current;

        public int SaveCount { get; private set; }
        public bool ShouldThrow { get; set; }

        public UniTask Save()
        {
            SaveCount++;

            if (ShouldThrow == true)
            {
                return UniTask.FromException(new InvalidOperationException("Save failed"));
            }

            _current = new UniTaskCompletionSource();

            return _current.Task;
        }

        public void CompleteSave()
        {
            _current.TrySetResult();
        }

        public UniTask<GameSaveData> Load()
        {
            throw new NotSupportedException();
        }

        public void Apply(GameSaveData data)
        {
            throw new NotSupportedException();
        }

        public UniTask Delete()
        {
            throw new NotSupportedException();
        }
    }
}
