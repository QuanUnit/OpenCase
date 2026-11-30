using System.Collections.Generic;
using QCore.UISystem.Panels;
using Features.Skins.Data;
using Shared.Tools.Pooling;
using UnityEngine;

namespace Features.OthersDrop.UI.Panels
{
    public class OthersDropBar : Panel
    {
        [SerializeField] private SkinView _skinViewPrefab;
        [SerializeField] private Transform _viewport;
        [SerializeField] private Transform _startPosition;
        
        [SerializeField] private int _skinsHistorySize = 10;

        private Queue<SkinView> _skinsHistory = new Queue<SkinView>();
        private ComponentPool<SkinView> _skinViewsPool;
        
        public void AddSkinView(Skin skin, ConfigureSkinViewAction configureAction)
        {
            ClearHistoryIfOutOfSize();
            _skinViewsPool ??= new ComponentPool<SkinView>(_skinViewPrefab, _viewport);

            var skinView = _skinViewsPool.Get(_viewport);
            skinView.transform.SetPositionAndRotation(_startPosition.position, _startPosition.rotation);
            configureAction.Invoke(skin, skinView);
            _skinsHistory.Enqueue(skinView);
        }

        private void ClearHistoryIfOutOfSize()
        {
            if (_skinsHistory.Count <= _skinsHistorySize) return;

            var forRemoveCount = _skinsHistory.Count - _skinsHistorySize;

            for (var i = 0; i < forRemoveCount; i++)
            {
                var view = _skinsHistory.Dequeue();
                _skinViewsPool.Release(view);
            }
        }

        public delegate void ConfigureSkinViewAction(Skin skin, SkinView view);
    }
}