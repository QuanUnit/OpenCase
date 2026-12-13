using UnityEngine;
using UnityEngine.Experimental.Rendering;
using Object = UnityEngine.Object;

namespace Shared.ContentLoading
{
    public class TextureContentSizeEstimator : IContentSizeEstimator
    {
        public bool TryEstimate(Object asset, out ContentMemory memory)
        {
            var texture = GetTexture(asset);

            if (texture == null)
            {
                memory = default;

                return false;
            }

            var bytes = (long)GraphicsFormatUtility.ComputeMipChainSize(texture.width, texture.height, texture.graphicsFormat, texture.mipmapCount);
            memory = new ContentMemory(texture, bytes);

            return true;
        }

        private Texture GetTexture(Object asset)
        {
            if (asset is Sprite sprite)
            {
                return sprite.texture;
            }

            return asset as Texture;
        }
    }
}
