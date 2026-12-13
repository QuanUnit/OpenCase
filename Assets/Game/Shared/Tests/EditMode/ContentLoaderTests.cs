using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using Shared.ContentLoading;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.TestTools;

namespace Shared.Tests.EditMode
{
    public class ContentLoaderTests
    {
        private FakeContentAssetSource _source;
        private ContentLoader _loader;
        private Texture2D _texture;
        private Texture2D _otherTexture;
        private Texture2D _thirdTexture;
        private FakeContentSizeEstimator _sizeEstimator;
        private readonly List<ContentLoadingConfig> _configs = new List<ContentLoadingConfig>();

        [SetUp]
        public void SetUp()
        {
            _source = new FakeContentAssetSource();
            _sizeEstimator = new FakeContentSizeEstimator();
            _loader = CreateLoader(0);
            _texture = new Texture2D(1, 1);
            _otherTexture = new Texture2D(1, 1);
            _thirdTexture = new Texture2D(1, 1);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_texture);
            Object.DestroyImmediate(_otherTexture);
            Object.DestroyImmediate(_thirdTexture);

            foreach (var config in _configs)
            {
                Object.DestroyImmediate(config);
            }

            _configs.Clear();
        }

        [Test]
        public void Acquire_SameKeyTwice_StartsOneLoad()
        {
            _loader.Acquire<Texture2D>(Reference("atlas", "a"));
            _loader.Acquire<Texture2D>(Reference("atlas", "a"));

            Assert.AreEqual(1, _source.BeganCount);
        }

        [Test]
        public void Acquire_DifferentSpritesSameAtlas_AreDifferentKeys()
        {
            _loader.Acquire<Texture2D>(Reference("atlas", "a"));
            _loader.Acquire<Texture2D>(Reference("atlas", "b"));

            Assert.AreEqual(2, _source.BeganCount);
            Assert.AreEqual(2, _loader.TrackedKeysCount);
        }

        [Test]
        public void Acquire_AfterLoaded_HandleLoadedImmediately()
        {
            var first = _loader.Acquire<Texture2D>(Reference("atlas", "a"));
            _source.Operations[0].Succeed(_texture);

            var second = _loader.Acquire<Texture2D>(Reference("atlas", "a"));

            Assert.AreEqual(ContentLoadState.Loaded, first.State);
            Assert.AreEqual(ContentLoadState.Loaded, second.State);
            Assert.AreSame(_texture, second.Asset);
            Assert.AreEqual(1, _source.BeganCount);
        }

        [Test]
        public void Dispose_LastHandle_ReleasesAsset()
        {
            var handle = _loader.Acquire<Texture2D>(Reference("atlas", "a"));
            _source.Operations[0].Succeed(_texture);

            handle.Dispose();

            Assert.AreEqual(1, _source.ReleasedCount);
            Assert.AreEqual(0, _loader.TrackedKeysCount);
            Assert.AreEqual(ContentLoadState.Released, handle.State);
            Assert.IsNull(handle.Asset);
        }

        [Test]
        public void Dispose_OneOfTwoHandles_KeepsAsset()
        {
            var first = _loader.Acquire<Texture2D>(Reference("atlas", "a"));
            var second = _loader.Acquire<Texture2D>(Reference("atlas", "a"));
            _source.Operations[0].Succeed(_texture);

            first.Dispose();

            Assert.AreEqual(0, _source.ReleasedCount);
            Assert.AreEqual(1, _loader.TrackedKeysCount);
            Assert.AreSame(_texture, second.Asset);
        }

        [Test]
        public void Dispose_WhileLoading_ReleasesWhenLoadCompletes()
        {
            var handle = _loader.Acquire<Texture2D>(Reference("atlas", "a"));

            handle.Dispose();

            Assert.AreEqual(0, _source.ReleasedCount);

            _source.Operations[0].Succeed(_texture);

            Assert.AreEqual(1, _source.ReleasedCount);
            Assert.AreEqual(0, _loader.TrackedKeysCount);
            Assert.IsNull(handle.Asset);
        }

        [Test]
        public void Dispose_Twice_ReleasesOnce()
        {
            var first = _loader.Acquire<Texture2D>(Reference("atlas", "a"));
            var second = _loader.Acquire<Texture2D>(Reference("atlas", "a"));
            _source.Operations[0].Succeed(_texture);

            first.Dispose();
            first.Dispose();

            Assert.AreEqual(0, _source.ReleasedCount);

            second.Dispose();

            Assert.AreEqual(1, _source.ReleasedCount);
        }

        [Test]
        public void WaitAsync_Cancelled_KeepsHandleAlive()
        {
            var handle = _loader.Acquire<Texture2D>(Reference("atlas", "a"));
            using var source = new CancellationTokenSource();

            var task = handle.WaitAsync(source.Token);
            source.Cancel();

            Assert.AreEqual(UniTaskStatus.Canceled, task.Status);
            Assert.AreEqual(ContentLoadState.Loading, handle.State);
            Assert.AreEqual(1, _loader.TrackedKeysCount);

            _source.Operations[0].Succeed(_texture);

            Assert.AreSame(_texture, handle.Asset);
            Assert.AreEqual(0, _source.ReleasedCount);
        }

        [Test]
        public void Acquire_LoadCompletesSynchronously_HandleLoadedAndNotReleased()
        {
            _source.SynchronousResult = _texture;

            var handle = _loader.Acquire<Texture2D>(Reference("atlas", "a"));

            Assert.AreEqual(ContentLoadState.Loaded, handle.State);
            Assert.AreSame(_texture, handle.Asset);
            Assert.AreEqual(0, _source.ReleasedCount);
            Assert.AreEqual(1, _loader.TrackedKeysCount);
        }

        [Test]
        public void Dispose_StaleHandleAfterReacquire_ReleasesOnceAndKeepsNewEntry()
        {
            _source.SynchronousResult = _texture;
            var handle = _loader.Acquire<Texture2D>(Reference("atlas", "a"));

            handle.Dispose();
            handle.Dispose();

            Assert.AreEqual(1, _source.ReleasedCount);
            Assert.AreEqual(0, _loader.TrackedKeysCount);

            var next = _loader.Acquire<Texture2D>(Reference("atlas", "a"));
            handle.Dispose();

            Assert.AreEqual(1, _source.ReleasedCount);
            Assert.AreEqual(1, _loader.TrackedKeysCount);
            Assert.AreEqual(ContentLoadState.Loaded, next.State);
        }

        [Test]
        public void Acquire_SameKeyDifferentType_Throws()
        {
            _loader.Acquire<Texture2D>(Reference("atlas", "a"));

            Assert.Throws<System.InvalidOperationException>(() => _loader.Acquire<Sprite>(Reference("atlas", "a")));
        }

        [Test]
        public void Acquire_LoadFails_HandleFailedAndWarningLogged()
        {
            var first = _loader.Acquire<Texture2D>(Reference("atlas", "a"));
            var second = _loader.Acquire<Texture2D>(Reference("atlas", "a"));

            LogAssert.Expect(LogType.Warning, "Content load failed: atlas[a]");
            _source.Operations[0].Fail();

            Assert.AreEqual(ContentLoadState.Failed, first.State);
            Assert.AreEqual(ContentLoadState.Failed, second.State);
            Assert.IsNull(first.Asset);
            Assert.AreEqual(1, _loader.TrackedKeysCount);

            first.Dispose();
            second.Dispose();

            Assert.AreEqual(0, _loader.TrackedKeysCount);
        }

        [Test]
        public void Acquire_BeginThrows_DoesNotTrackKey()
        {
            _source.IsBeginThrowing = true;

            Assert.Throws<System.InvalidOperationException>(() => _loader.Acquire<Texture2D>(Reference("atlas", "a")));
            Assert.AreEqual(0, _loader.TrackedKeysCount);

            _source.IsBeginThrowing = false;
            _source.SynchronousResult = _texture;

            var handle = _loader.Acquire<Texture2D>(Reference("atlas", "a"));

            Assert.AreEqual(ContentLoadState.Loaded, handle.State);
            Assert.AreEqual(1, _loader.TrackedKeysCount);
        }

        [Test]
        public void Dispose_LastHandleWithinBudget_KeepsAssetCached()
        {
            _loader = CreateLoader(2);
            _sizeEstimator.Set(_texture, _texture, Megabytes(1));
            var handle = _loader.Acquire<Texture2D>(Reference("atlas", "a"));
            _source.Operations[0].Succeed(_texture);

            handle.Dispose();

            Assert.AreEqual(0, _source.ReleasedCount);
            Assert.AreEqual(1, _loader.TrackedKeysCount);
            Assert.AreEqual(Megabytes(1), _loader.CachedBytes);
            Assert.AreEqual(ContentLoadState.Released, handle.State);
            Assert.IsNull(handle.Asset);
        }

        [Test]
        public void Acquire_CachedKey_LoadedImmediatelyWithoutNewLoad()
        {
            _loader = CreateLoader(2);
            _sizeEstimator.Set(_texture, _texture, Megabytes(1));
            var first = _loader.Acquire<Texture2D>(Reference("atlas", "a"));
            _source.Operations[0].Succeed(_texture);
            first.Dispose();

            var second = _loader.Acquire<Texture2D>(Reference("atlas", "a"));

            Assert.AreEqual(ContentLoadState.Loaded, second.State);
            Assert.AreSame(_texture, second.Asset);
            Assert.AreEqual(1, _source.BeganCount);
            Assert.AreEqual(0, _loader.CachedBytes);
        }

        [Test]
        public void Acquire_OtherKeyOfCachedGroup_RemovesGroupFromCache()
        {
            _loader = CreateLoader(2);
            _sizeEstimator.Set(_texture, _texture, Megabytes(1));
            var first = _loader.Acquire<Texture2D>(Reference("atlas", "a"));
            _source.Operations[0].Succeed(_texture);
            first.Dispose();

            _loader.Acquire<Texture2D>(Reference("atlas", "b"));

            Assert.AreEqual(0, _loader.CachedBytes);
            Assert.AreEqual(2, _loader.TrackedKeysCount);
        }

        [Test]
        public void Dispose_OverBudget_EvictsLeastRecentlyUsedGroup()
        {
            _loader = CreateLoader(2);
            _sizeEstimator.Set(_texture, _texture, Megabytes(1));
            _sizeEstimator.Set(_otherTexture, _otherTexture, Megabytes(1));
            _sizeEstimator.Set(_thirdTexture, _thirdTexture, Megabytes(1));
            var first = LoadedHandle("first", _texture);
            var second = LoadedHandle("second", _otherTexture);
            var third = LoadedHandle("third", _thirdTexture);

            first.Dispose();
            second.Dispose();
            third.Dispose();

            Assert.AreEqual(1, _source.ReleasedCount);
            Assert.AreEqual(Megabytes(2), _loader.CachedBytes);
            Assert.AreEqual(ContentLoadState.Loaded, _loader.Acquire<Texture2D>(Reference("second", "a")).State);
            Assert.AreEqual(ContentLoadState.Loaded, _loader.Acquire<Texture2D>(Reference("third", "a")).State);
            Assert.AreEqual(ContentLoadState.Loading, _loader.Acquire<Texture2D>(Reference("first", "a")).State);
        }

        [Test]
        public void Dispose_OneKeyOfGroupStillUsed_GroupNotCached()
        {
            _loader = CreateLoader(0);
            var first = _loader.Acquire<Texture2D>(Reference("atlas", "a"));
            _loader.Acquire<Texture2D>(Reference("atlas", "b"));
            _source.Operations[0].Succeed(_texture);
            _source.Operations[1].Succeed(_texture);

            first.Dispose();

            Assert.AreEqual(0, _source.ReleasedCount);
            Assert.AreEqual(2, _loader.TrackedKeysCount);
            Assert.AreEqual(0, _loader.CachedBytes);
        }

        [Test]
        public void Dispose_GroupOverBudget_EvictsAllKeysOfGroup()
        {
            _loader = CreateLoader(0);
            var first = _loader.Acquire<Texture2D>(Reference("atlas", "a"));
            var second = _loader.Acquire<Texture2D>(Reference("atlas", "b"));
            _source.Operations[0].Succeed(_texture);
            _source.Operations[1].Succeed(_texture);

            first.Dispose();
            second.Dispose();

            Assert.AreEqual(2, _source.ReleasedCount);
            Assert.AreEqual(0, _loader.TrackedKeysCount);
        }

        [Test]
        public void Dispose_KeysSharingMemoryOwner_CountedOnce()
        {
            _loader = CreateLoader(2);
            _sizeEstimator.Set(_texture, _thirdTexture, Megabytes(1));
            _sizeEstimator.Set(_otherTexture, _thirdTexture, Megabytes(1));
            var first = _loader.Acquire<Texture2D>(Reference("atlas", "a"));
            var second = _loader.Acquire<Texture2D>(Reference("atlas", "b"));
            _source.Operations[0].Succeed(_texture);
            _source.Operations[1].Succeed(_otherTexture);

            first.Dispose();
            second.Dispose();

            Assert.AreEqual(Megabytes(1), _loader.CachedBytes);
        }

        [Test]
        public void Dispose_UnknownAssetType_UsesDefaultSize()
        {
            _loader = CreateLoader(2);
            var handle = LoadedHandle("atlas", _texture);

            handle.Dispose();

            Assert.AreEqual(1024, _loader.CachedBytes);
        }

        [Test]
        public void Dispose_FailedLoad_NotCached()
        {
            _loader = CreateLoader(2);
            var handle = _loader.Acquire<Texture2D>(Reference("atlas", "a"));
            LogAssert.Expect(LogType.Warning, "Content load failed: atlas[a]");
            _source.Operations[0].Fail();

            handle.Dispose();

            Assert.AreEqual(1, _source.ReleasedCount);
            Assert.AreEqual(0, _loader.TrackedKeysCount);
            Assert.AreEqual(0, _loader.CachedBytes);
        }

        private ContentLoader CreateLoader(int cacheBudgetMegabytes)
        {
            var config = new ContentLoadingConfigBuilder().WithCacheBudgetMegabytes(cacheBudgetMegabytes).Build();
            _configs.Add(config);

            return new ContentLoader(_source, config, new List<IContentSizeEstimator> { _sizeEstimator });
        }

        private ContentHandle<Texture2D> LoadedHandle(string guid, Texture2D texture)
        {
            var handle = _loader.Acquire<Texture2D>(Reference(guid, "a"));
            _source.Operations[_source.Operations.Count - 1].Succeed(texture);

            return handle;
        }

        private long Megabytes(int value)
        {
            return value * 1024L * 1024L;
        }

        private AssetReference Reference(string guid, string subObjectName)
        {
            var reference = new AssetReference(guid);
            reference.SubObjectName = subObjectName;

            return reference;
        }
    }
}
