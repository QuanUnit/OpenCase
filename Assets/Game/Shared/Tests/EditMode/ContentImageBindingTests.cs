using System.Collections.Generic;
using NUnit.Framework;
using Shared.ContentLoading;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.TestTools;

namespace Shared.Tests.EditMode
{
    public class ContentImageBindingTests
    {
        private FakeContentAssetSource _assetSource;
        private ContentLoader _loader;
        private FakeContentImageView _view;
        private ContentImageBinding _binding;
        private Texture2D _texture;
        private Sprite _spriteA;
        private Sprite _spriteB;
        private ContentLoadingConfig _config;

        [SetUp]
        public void SetUp()
        {
            _assetSource = new FakeContentAssetSource();
            _config = new ContentLoadingConfigBuilder().Build();
            _loader = new ContentLoader(_assetSource, _config, new List<IContentSizeEstimator>());
            _view = new FakeContentImageView();
            _binding = new ContentImageBinding(_view);
            _texture = new Texture2D(2, 2);
            _spriteA = Sprite.Create(_texture, new Rect(0, 0, 2, 2), Vector2.zero);
            _spriteB = Sprite.Create(_texture, new Rect(0, 0, 1, 1), Vector2.zero);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_spriteA);
            Object.DestroyImmediate(_spriteB);
            Object.DestroyImmediate(_texture);
            Object.DestroyImmediate(_config);
        }

        [Test]
        public void Bind_AlreadyLoaded_ShowsWithoutLoading()
        {
            _assetSource.SynchronousResult = _spriteA;

            _binding.Bind(Source("atlas", "a"));

            CollectionAssert.AreEqual(new[] { "Show" }, _view.Calls);
            Assert.AreSame(_spriteA, _view.ShownSprite);
        }

        [Test]
        public void Bind_NotLoaded_HidesAndShowsLoadingThenSprite()
        {
            _binding.Bind(Source("atlas", "a"));

            CollectionAssert.AreEqual(new[] { "Hide", "LoadingOn" }, _view.Calls);

            _assetSource.Operations[0].Succeed(_spriteA);

            CollectionAssert.AreEqual(new[] { "Hide", "LoadingOn", "LoadingOff", "Show" }, _view.Calls);
            Assert.AreSame(_spriteA, _view.ShownSprite);
        }

        [Test]
        public void Rebind_AcquiresNewBeforeReleasingOld()
        {
            _assetSource.SynchronousResult = _spriteA;
            _binding.Bind(Source("atlas", "a"));

            _binding.Bind(Source("atlas", "a"));

            Assert.AreEqual(1, _assetSource.BeganCount);
            Assert.AreEqual(0, _assetSource.ReleasedCount);
            Assert.AreEqual(1, _loader.TrackedKeysCount);
        }

        [Test]
        public void Rebind_DifferentKey_ReleasesOld()
        {
            _assetSource.SynchronousResult = _spriteA;
            _binding.Bind(Source("atlas", "a"));

            _binding.Bind(Source("otherAtlas", "b"));

            Assert.AreEqual(2, _assetSource.BeganCount);
            Assert.AreEqual(1, _assetSource.ReleasedCount);
        }

        [Test]
        public void Bind_ResultForPreviousSource_IsIgnored()
        {
            _binding.Bind(Source("atlas", "a"));
            _binding.Bind(Source("atlas", "b"));

            _assetSource.Operations[0].Succeed(_spriteA);

            Assert.IsFalse(_view.IsSpriteVisible);
            Assert.IsTrue(_view.IsLoading);

            _assetSource.Operations[1].Succeed(_spriteB);

            Assert.AreSame(_spriteB, _view.ShownSprite);
            Assert.IsFalse(_view.IsLoading);
        }

        [Test]
        public void Disable_WhileLoading_ReleasesAndDoesNotShow()
        {
            _binding.Bind(Source("atlas", "a"));

            _binding.Deactivate();
            _assetSource.Operations[0].Succeed(_spriteA);

            Assert.IsFalse(_view.IsSpriteVisible);
            Assert.IsFalse(_view.IsLoading);
            Assert.AreEqual(1, _assetSource.ReleasedCount);
            Assert.AreEqual(0, _loader.TrackedKeysCount);
        }

        [Test]
        public void Activate_AfterDeactivate_ReacquiresSameSource()
        {
            _assetSource.SynchronousResult = _spriteA;
            _binding.Bind(Source("atlas", "a"));
            _binding.Deactivate();

            Assert.IsFalse(_view.IsSpriteVisible);
            Assert.AreEqual(0, _loader.TrackedKeysCount);

            _binding.Activate();

            Assert.AreEqual(2, _assetSource.BeganCount);
            Assert.AreSame(_spriteA, _view.ShownSprite);
        }

        [Test]
        public void Bind_WhileDeactivated_DoesNotAcquireUntilActivated()
        {
            _assetSource.SynchronousResult = _spriteA;
            _binding.Deactivate();

            _binding.Bind(Source("atlas", "a"));

            Assert.AreEqual(0, _assetSource.BeganCount);

            _binding.Activate();

            Assert.AreEqual(1, _assetSource.BeganCount);
            Assert.AreSame(_spriteA, _view.ShownSprite);
        }

        [Test]
        public void Clear_WhileDeactivated_ActivateDoesNotAcquirePreviousSource()
        {
            _assetSource.SynchronousResult = _spriteA;
            _binding.Bind(Source("atlas", "a"));
            _binding.Deactivate();

            _binding.Clear();
            _binding.Activate();

            Assert.AreEqual(1, _assetSource.BeganCount);
            Assert.IsFalse(_view.IsSpriteVisible);
        }

        [Test]
        public void Dispose_WhileLoading_ReleasesWithoutViewCalls()
        {
            _binding.Bind(Source("atlas", "a"));
            var callsCount = _view.Calls.Count;

            _binding.Dispose();
            _assetSource.Operations[0].Succeed(_spriteA);

            Assert.AreEqual(callsCount, _view.Calls.Count);
            Assert.AreEqual(1, _assetSource.ReleasedCount);
        }

        [Test]
        public void Bind_LoadFailed_HidesImageAndIndicator()
        {
            _binding.Bind(Source("atlas", "a"));

            LogAssert.Expect(LogType.Warning, "Content load failed: atlas[a]");
            _assetSource.Operations[0].Fail();

            Assert.IsFalse(_view.IsSpriteVisible);
            Assert.IsFalse(_view.IsLoading);
        }

        [Test]
        public void Bind_EmptySource_HidesImage()
        {
            _assetSource.SynchronousResult = _spriteA;
            _binding.Bind(Source("atlas", "a"));

            _binding.Bind(default);

            Assert.IsFalse(_view.IsSpriteVisible);
            Assert.AreEqual(1, _assetSource.ReleasedCount);
        }

        [Test]
        public void Clear_WhileLoading_ReleasesAndHidesIndicator()
        {
            _binding.Bind(Source("atlas", "a"));

            _binding.Clear();
            _assetSource.Operations[0].Succeed(_spriteA);

            Assert.IsFalse(_view.IsSpriteVisible);
            Assert.IsFalse(_view.IsLoading);
            Assert.AreEqual(1, _assetSource.ReleasedCount);
        }

        [Test]
        public void Bind_WhileActivationPending_DoesNotAcquirePreviousSource()
        {
            _assetSource.SynchronousResult = _spriteA;
            _binding.Bind(Source("atlas", "a"));
            _binding.Deactivate();
            _binding.MarkActivationPending();

            _binding.Bind(Source("atlas", "b"));
            _binding.Tick();

            Assert.AreEqual(2, _assetSource.BeganCount);
            Assert.AreEqual(1, _loader.TrackedKeysCount);
            Assert.AreSame(_spriteA, _view.ShownSprite);
        }

        [Test]
        public void Tick_WhenPending_ReacquiresSource()
        {
            _assetSource.SynchronousResult = _spriteA;
            _binding.Bind(Source("atlas", "a"));
            _binding.Deactivate();
            _binding.MarkActivationPending();

            _binding.Tick();

            Assert.AreEqual(2, _assetSource.BeganCount);
            Assert.AreEqual(1, _loader.TrackedKeysCount);
            Assert.AreSame(_spriteA, _view.ShownSprite);

            _binding.Tick();

            Assert.AreEqual(2, _assetSource.BeganCount);
        }

        [Test]
        public void Deactivate_WhilePending_DoesNotAcquire()
        {
            _assetSource.SynchronousResult = _spriteA;
            _binding.Bind(Source("atlas", "a"));
            _binding.Deactivate();
            _binding.MarkActivationPending();

            _binding.Deactivate();
            _binding.Tick();

            Assert.AreEqual(1, _assetSource.BeganCount);
            Assert.AreEqual(0, _loader.TrackedKeysCount);
            Assert.IsFalse(_view.IsSpriteVisible);
        }

        private ContentImageSource Source(string guid, string subObjectName)
        {
            var reference = new AssetReference(guid);
            reference.SubObjectName = subObjectName;

            return new ContentImageSource(_loader, reference);
        }
    }
}
