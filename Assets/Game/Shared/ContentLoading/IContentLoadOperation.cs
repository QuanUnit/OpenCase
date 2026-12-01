using System;
using Object = UnityEngine.Object;

namespace Shared.ContentLoading
{
    public interface IContentLoadOperation
    {
        bool IsSucceeded { get; }

        Object Result { get; }

        void WhenDone(Action callback);
    }
}
