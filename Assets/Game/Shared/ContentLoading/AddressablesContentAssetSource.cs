using System;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using Object = UnityEngine.Object;

namespace Shared.ContentLoading
{
    public class AddressablesContentAssetSource : IContentAssetSource
    {
        public IContentLoadOperation Begin<T>(AssetReference reference) where T : Object
        {
            var handle = Addressables.LoadAssetAsync<T>(reference.RuntimeKey);

            return new Operation<T>(handle);
        }

        public void Release(IContentLoadOperation operation)
        {
            ((IAddressablesOperation)operation).Release();
        }

        private interface IAddressablesOperation
        {
            void Release();
        }

        private sealed class Operation<T> : IContentLoadOperation, IAddressablesOperation where T : Object
        {
            private readonly AsyncOperationHandle<T> _handle;

            public Operation(AsyncOperationHandle<T> handle)
            {
                _handle = handle;
            }

            public bool IsSucceeded => _handle.Status == AsyncOperationStatus.Succeeded;

            public Object Result => _handle.Result;

            public void WhenDone(Action callback)
            {
                if (_handle.IsDone == true)
                {
                    callback();

                    return;
                }

                _handle.Completed += _ => callback();
            }

            public void Release()
            {
                Addressables.Release(_handle);
            }
        }
    }
}
