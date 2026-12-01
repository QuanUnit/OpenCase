using UnityEngine;

namespace Shared.ContentLoading
{
    public interface IContentImageView
    {
        void ShowSprite(Sprite sprite);

        void HideSprite();

        void SetLoading(bool isLoading);
    }
}
