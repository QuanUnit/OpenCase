using NUnit.Framework;
using Shared.Tools.Pooling;
using UnityEngine;

namespace Shared.Tests.EditMode
{
    public class ComponentPoolTests
    {
        private GameObject _root;
        private Transform _parent;
        private Transform _prefab;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("PoolRoot");
            _parent = new GameObject("Parent").transform;
            _prefab = new GameObject("Prefab").transform;
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_root);
            Object.DestroyImmediate(_parent.gameObject);
            Object.DestroyImmediate(_prefab.gameObject);
        }

        [Test]
        public void Get_AfterRelease_ReturnsSameInstance()
        {
            var pool = new ComponentPool<Transform>(_prefab, _root.transform);
            var first = pool.Get(_parent);

            pool.Release(first);
            var second = pool.Get(_parent);

            Assert.AreSame(first, second);
            Assert.IsTrue(second.gameObject.activeSelf);
            Assert.AreSame(_parent, second.parent);
        }

        [Test]
        public void ReleaseAll_DeactivatesAll()
        {
            var pool = new ComponentPool<Transform>(_prefab, _root.transform);
            var first = pool.Get(_parent);
            var second = pool.Get(_parent);

            pool.ReleaseAll();

            Assert.IsFalse(first.gameObject.activeSelf);
            Assert.IsFalse(second.gameObject.activeSelf);
        }
    }
}
