using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace Shared.Tools.Pooling
{
    public class ComponentPool<T> where T : Component
    {
        private readonly T _prefab;
        private readonly Transform _inactiveRoot;
        private readonly ObjectPool<T> _pool;
        private readonly List<T> _activeItems = new List<T>();

        public ComponentPool(T prefab, Transform inactiveRoot)
        {
            _prefab = prefab;
            _inactiveRoot = inactiveRoot;
            _pool = new ObjectPool<T>(CreateItem, GetItemHandle, ReleaseItemHandle, DestroyItemHandle, Application.isEditor);
        }

        public T Get(Transform parent)
        {
            var item = _pool.Get();

            item.transform.SetParent(parent, false);
            item.transform.SetAsLastSibling();

            return item;
        }

        public void Prewarm(int count)
        {
            var items = new List<T>(count);

            for (var index = 0; index < count - _pool.CountInactive; index++)
            {
                items.Add(CreateItem());
            }

            foreach (var item in items)
            {
                _pool.Release(item);
            }
        }

        public void Release(T item)
        {
            _pool.Release(item);
        }

        public void ReleaseAll()
        {
            var items = _activeItems.ToArray();

            foreach (var item in items)
            {
                _pool.Release(item);
            }
        }

        private T CreateItem()
        {
            var item = Object.Instantiate(_prefab, _inactiveRoot);
            item.gameObject.SetActive(false);

            return item;
        }

        private void GetItemHandle(T item)
        {
            _activeItems.Add(item);
            item.gameObject.SetActive(true);
        }

        private void ReleaseItemHandle(T item)
        {
            _activeItems.Remove(item);
            item.gameObject.SetActive(false);
        }

        private void DestroyItemHandle(T item)
        {
            Object.Destroy(item.gameObject);
        }
    }
}
