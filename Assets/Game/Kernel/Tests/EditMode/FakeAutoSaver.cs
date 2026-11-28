using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Features.Saves.Services;

namespace Kernel.Tests.EditMode
{
    public class FakeAutoSaver : IAutoSaver
    {
        private readonly List<string> _callOrder;
        private readonly UniTaskCompletionSource _disableCompletion = new UniTaskCompletionSource();

        public FakeAutoSaver(List<string> callOrder)
        {
            _callOrder = callOrder;
        }

        public void Enable()
        {
            _callOrder.Add("enable");
        }

        public UniTask Disable()
        {
            _callOrder.Add("disable");

            return _disableCompletion.Task;
        }

        public void CompleteDisable()
        {
            _disableCompletion.TrySetResult();
        }
    }
}
