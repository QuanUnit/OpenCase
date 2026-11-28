using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Features.Saves.Data;
using Features.Saves.Services;

namespace Kernel.Tests.EditMode
{
    public class FakeSaveService : ISaveService
    {
        private readonly List<string> _callOrder;
        private readonly GameSaveData _loadResult;

        public GameSaveData AppliedData { get; private set; }
        public int ApplyCount { get; private set; }
        public bool ThrowOnApply { get; set; }
        public bool ThrowOnDelete { get; set; }

        public FakeSaveService(List<string> callOrder, GameSaveData loadResult)
        {
            _callOrder = callOrder;
            _loadResult = loadResult;
        }

        public UniTask<GameSaveData> Load()
        {
            _callOrder.Add("load");

            return UniTask.FromResult(_loadResult);
        }

        public void Apply(GameSaveData data)
        {
            _callOrder.Add("apply");

            if (ThrowOnApply == true)
            {
                throw new InvalidOperationException("apply failed");
            }

            ApplyCount++;
            AppliedData = data;
        }

        public UniTask Save()
        {
            _callOrder.Add("save");

            return UniTask.CompletedTask;
        }

        public UniTask Delete()
        {
            _callOrder.Add("delete");

            if (ThrowOnDelete == true)
            {
                throw new InvalidOperationException("delete failed");
            }

            return UniTask.CompletedTask;
        }
    }
}
