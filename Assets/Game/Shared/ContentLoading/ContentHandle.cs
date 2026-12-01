using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Object = UnityEngine.Object;

namespace Shared.ContentLoading
{
    public sealed class ContentHandle<T> : IDisposable where T : Object
    {
        private readonly ContentLoadEntry _entry;
        private readonly Action<ContentLoadEntry> _releaseHandle;

        private bool _isReleased;

        internal ContentHandle(ContentLoadEntry entry, Action<ContentLoadEntry> releaseHandle)
        {
            _entry = entry;
            _releaseHandle = releaseHandle;
        }

        public ContentLoadState State => _isReleased == true ? ContentLoadState.Released : _entry.State;

        public T Asset => State == ContentLoadState.Loaded ? _entry.Asset as T : null;

        public UniTask WaitAsync(CancellationToken cancellationToken)
        {
            if (State != ContentLoadState.Loading)
            {
                return UniTask.CompletedTask;
            }

            return _entry.Completion.Task.AttachExternalCancellation(cancellationToken);
        }

        public void Dispose()
        {
            if (_isReleased == true)
            {
                return;
            }

            _isReleased = true;
            _releaseHandle(_entry);
        }
    }
}
