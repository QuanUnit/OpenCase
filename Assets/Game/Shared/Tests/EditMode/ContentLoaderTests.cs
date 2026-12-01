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

        [SetUp]
        public void SetUp()
        {
            _source = new FakeContentAssetSource();
            _loader = new ContentLoader(_source);
            _texture = new Texture2D(1, 1);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_texture);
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

        private AssetReference Reference(string guid, string subObjectName)
        {
            var reference = new AssetReference(guid);
            reference.SubObjectName = subObjectName;

            return reference;
        }
    }
}
