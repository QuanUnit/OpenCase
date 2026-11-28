using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Features.Saves.Storage;

namespace Features.Saves.Tests.EditMode
{
    public class FakeSaveStorage : ISaveStorage
    {
        public List<string> Candidates { get; } = new List<string>();
        public Exception LoadException { get; set; }
        public string SavedJson { get; private set; }
        public int DeleteCount { get; private set; }

        public UniTask<IReadOnlyList<string>> Load()
        {
            if (LoadException != null)
            {
                throw LoadException;
            }

            return UniTask.FromResult<IReadOnlyList<string>>(Candidates);
        }

        public UniTask Save(string json)
        {
            SavedJson = json;

            return UniTask.CompletedTask;
        }

        public UniTask Delete()
        {
            DeleteCount++;

            return UniTask.CompletedTask;
        }
    }
}
