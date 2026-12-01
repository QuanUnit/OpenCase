using Shared.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Shared.ContentLoading
{
    public class AsyncImage : MonoBehaviour, IContentImageView
    {
        [SerializeField] private Image _image;
        [SerializeField] private LoadingIndicator _indicator;

        private ContentImageBinding _binding;

        private ContentImageBinding Binding => _binding ??= new ContentImageBinding(this);

        private void OnEnable()
        {
            Binding.MarkActivationPending();
        }

        private void LateUpdate()
        {
            Binding.Tick();
        }

        private void OnDisable()
        {
            Binding.Deactivate();
        }

        private void OnDestroy()
        {
            Binding.Dispose();
        }

        public void Bind(ContentImageSource source)
        {
            SyncInactiveState();
            Binding.Bind(source);
        }

        public void Clear()
        {
            SyncInactiveState();
            Binding.Clear();
        }

        private void SyncInactiveState()
        {
            if (isActiveAndEnabled == true)
            {
                return;
            }

            Binding.Deactivate();
        }

        void IContentImageView.ShowSprite(Sprite sprite)
        {
            _image.sprite = sprite;
            _image.enabled = true;
        }

        void IContentImageView.HideSprite()
        {
            _image.enabled = false;
            _image.sprite = null;
        }

        void IContentImageView.SetLoading(bool isLoading)
        {
            if (isLoading == true)
            {
                _indicator.Show();

                return;
            }

            _indicator.Hide();
        }
    }
}
