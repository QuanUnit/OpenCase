using System.Collections.Generic;
using QCore.UISystem.Panels;
using Features.Skins.Data;
using Features.OthersDrop.UI.Views;
using Shared.Tools.Pooling;
using UnityEngine;

namespace Features.OthersDrop.UI.Panels
{
    public class OthersDropBar : Panel
    {
        [SerializeField] private OthersDropItem _itemPrefab;
        [SerializeField] private Transform _viewport;
        [SerializeField] private Transform _startPosition;
        
        [SerializeField] private int _skinsHistorySize = 10;

        private const string RecalculateLayoutMessage = "RecalculateLayout";

        private Queue<OthersDropItem> _skinsHistory = new Queue<OthersDropItem>();
        private ComponentPool<OthersDropItem> _itemsPool;
        
        public void AddItem(Skin skin, ConfigureItemAction configureAction)
        {
            ClearHistoryIfOutOfSize();
            _itemsPool ??= new ComponentPool<OthersDropItem>(_itemPrefab, _viewport);

            var item = _itemsPool.Get(_viewport);
            item.transform.SetPositionAndRotation(_startPosition.position, _startPosition.rotation);
            configureAction.Invoke(skin, item);
            _skinsHistory.Enqueue(item);

            _viewport.SendMessage(RecalculateLayoutMessage, SendMessageOptions.RequireReceiver);
        }

        private void ClearHistoryIfOutOfSize()
        {
            if (_skinsHistory.Count <= _skinsHistorySize) return;

            var forRemoveCount = _skinsHistory.Count - _skinsHistorySize;

            for (var i = 0; i < forRemoveCount; i++)
            {
                var view = _skinsHistory.Dequeue();
                view.Clear();
                _itemsPool.Release(view);
            }
        }

        public delegate void ConfigureItemAction(Skin skin, OthersDropItem view);
    }
}