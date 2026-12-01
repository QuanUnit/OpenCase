using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Shared.ContentLoading
{
    public class ContentImageBinding : IDisposable
    {
        private readonly IContentImageView _view;

        private ContentImageSource _source;
        private ContentHandle<Sprite> _handle;
        private CancellationTokenSource _waiting;
        private bool _isActive = true;
        private bool _isActivationPending;
        private bool _isLoadingShown;
        private int _version;

        public ContentImageBinding(IContentImageView view)
        {
            _view = view;
        }

        public void Bind(ContentImageSource source)
        {
            ResolvePendingActivation();

            if (source.IsEmpty == true)
            {
                Clear();

                return;
            }

            _source = source;

            if (_isActive == false)
            {
                return;
            }

            Acquire();
        }

        public void Clear()
        {
            ResolvePendingActivation();

            _source = default;

            Release();
            _view.HideSprite();
            ShowLoading(false);
        }

        public void Dispose()
        {
            _isActivationPending = false;
            _source = default;

            Release();
        }

        public void Activate()
        {
            _isActive = true;

            if (_source.IsEmpty == true || _handle != null)
            {
                return;
            }

            Acquire();
        }

        public void MarkActivationPending()
        {
            _isActivationPending = true;
        }

        public void Tick()
        {
            if (_isActivationPending == false)
            {
                return;
            }

            _isActivationPending = false;
            Activate();
        }

        public void Deactivate()
        {
            _isActivationPending = false;
            _isActive = false;

            if (_handle == null)
            {
                return;
            }

            Release();
            _view.HideSprite();
            ShowLoading(false);
        }

        private void ResolvePendingActivation()
        {
            if (_isActivationPending == false)
            {
                return;
            }

            _isActivationPending = false;
            _isActive = true;
            _source = default;

            Release();
        }

        private void Acquire()
        {
            var newHandle = _source.Loader.Acquire<Sprite>(_source.Reference);

            Release();

            _handle = newHandle;
            Present(newHandle);
        }

        private void Release()
        {
            _version++;
            _waiting?.Cancel();
            _waiting?.Dispose();
            _waiting = null;
            _handle?.Dispose();
            _handle = null;
        }

        private void Present(ContentHandle<Sprite> handle)
        {
            switch (handle.State)
            {
                case ContentLoadState.Loaded:
                    ShowLoading(false);
                    _view.ShowSprite(handle.Asset);

                    break;
                case ContentLoadState.Loading:
                    _view.HideSprite();
                    ShowLoading(true);
                    WaitAsync(handle, _version).Forget();

                    break;
                default:
                    _view.HideSprite();
                    ShowLoading(false);

                    break;
            }
        }

        private async UniTaskVoid WaitAsync(ContentHandle<Sprite> handle, int version)
        {
            var waiting = new CancellationTokenSource();
            _waiting = waiting;

            var isCanceled = await handle.WaitAsync(waiting.Token).SuppressCancellationThrow();

            if (isCanceled == true || version != _version)
            {
                return;
            }

            waiting.Dispose();
            _waiting = null;

            Present(handle);
        }

        private void ShowLoading(bool isLoading)
        {
            if (_isLoadingShown == isLoading)
            {
                return;
            }

            _isLoadingShown = isLoading;
            _view.SetLoading(isLoading);
        }
    }
}
