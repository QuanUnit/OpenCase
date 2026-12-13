using NUnit.Framework;
using Shared.ContentLoading;
using UnityEngine;

namespace Shared.Tests.EditMode
{
    public class TextureContentSizeEstimatorTests
    {
        private TextureContentSizeEstimator _estimator;
        private Texture2D _texture;
        private Sprite _sprite;
        private ContentLoadingConfig _notTexture;

        [SetUp]
        public void SetUp()
        {
            _estimator = new TextureContentSizeEstimator();
            _texture = new Texture2D(2, 2, TextureFormat.RGBA32, true);
            _sprite = Sprite.Create(_texture, new Rect(0, 0, 1, 1), Vector2.zero);
            _notTexture = ScriptableObject.CreateInstance<ContentLoadingConfig>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_sprite);
            Object.DestroyImmediate(_texture);
            Object.DestroyImmediate(_notTexture);
        }

        [Test]
        public void TryEstimate_Texture_ReturnsMipChainSizeOwnedByTexture()
        {
            var isEstimated = _estimator.TryEstimate(_texture, out var memory);

            Assert.IsTrue(isEstimated);
            Assert.AreSame(_texture, memory.Owner);
            Assert.AreEqual(20, memory.Bytes);
        }

        [Test]
        public void TryEstimate_Sprite_OwnedByItsTexture()
        {
            var isEstimated = _estimator.TryEstimate(_sprite, out var memory);

            Assert.IsTrue(isEstimated);
            Assert.AreSame(_texture, memory.Owner);
            Assert.AreEqual(20, memory.Bytes);
        }

        [Test]
        public void TryEstimate_NotTexture_ReturnsFalse()
        {
            var isEstimated = _estimator.TryEstimate(_notTexture, out _);

            Assert.IsFalse(isEstimated);
        }
    }
}
