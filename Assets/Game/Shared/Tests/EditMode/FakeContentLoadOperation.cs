using System;
using Shared.ContentLoading;
using Object = UnityEngine.Object;

namespace Shared.Tests.EditMode
{
    public class FakeContentLoadOperation : IContentLoadOperation
    {
        private bool _isDone;
        private Action _callback;

        public bool IsSucceeded { get; private set; }

        public Object Result { get; private set; }

        public void WhenDone(Action callback)
        {
            if (_isDone == true)
            {
                callback();

                return;
            }

            _callback = callback;
        }

        public void Succeed(Object result)
        {
            _isDone = true;
            IsSucceeded = true;
            Result = result;
            _callback?.Invoke();
        }

        public void Fail()
        {
            _isDone = true;
            IsSucceeded = false;
            _callback?.Invoke();
        }
    }
}
