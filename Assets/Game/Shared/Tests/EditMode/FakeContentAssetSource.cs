using System;
using System.Collections.Generic;
using Shared.ContentLoading;
using UnityEngine.AddressableAssets;
using Object = UnityEngine.Object;

namespace Shared.Tests.EditMode
{
    public class FakeContentAssetSource : IContentAssetSource
    {
        public List<FakeContentLoadOperation> Operations { get; } = new List<FakeContentLoadOperation>();

        public int BeganCount => Operations.Count;

        public int ReleasedCount { get; private set; }

        public Object SynchronousResult { get; set; }

        public bool IsBeginThrowing { get; set; }

        public IContentLoadOperation Begin<T>(AssetReference reference) where T : Object
        {
            if (IsBeginThrowing == true)
            {
                throw new InvalidOperationException("Begin failed");
            }

            var operation = new FakeContentLoadOperation();
            Operations.Add(operation);

            if (SynchronousResult != null)
            {
                operation.Succeed(SynchronousResult);
            }

            return operation;
        }

        public void Release(IContentLoadOperation operation)
        {
            ReleasedCount++;
        }
    }
}
