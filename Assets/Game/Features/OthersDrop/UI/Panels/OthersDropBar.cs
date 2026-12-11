using System.Collections.Generic;
using QCore.UISystem.Panels;
using Features.Skins.Data;
using Features.Skins.UI.Cards;
using Shared.Tools.Pooling;
using UnityEngine;

namespace Features.OthersDrop.UI.Panels
{
    public class OthersDropBar : Panel
    {
        [SerializeField] private SkinCard _skinCardPrefab;
        [SerializeField] private Transform _viewport;
        [SerializeField] private Transform _startPosition;
        
        [SerializeField] private int _skinsHistorySize = 10;

        private const string RecalculateLayoutMessage = "RecalculateLayout";

        private Queue<SkinCard> _skinsHistory = new Queue<SkinCard>();
        private ComponentPool<SkinCard> _skinCardsPool;
        
        public void AddSkinCard(Skin skin, ConfigureSkinCardAction configureAction)
        {
            ClearHistoryIfOutOfSize();
            _skinCardsPool ??= new ComponentPool<SkinCard>(_skinCardPrefab, _viewport);

            var skinCard = _skinCardsPool.Get(_viewport);
            skinCard.transform.SetPositionAndRotation(_startPosition.position, _startPosition.rotation);
            configureAction.Invoke(skin, skinCard);
            _skinsHistory.Enqueue(skinCard);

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
                _skinCardsPool.Release(view);
            }
        }

        public delegate void ConfigureSkinCardAction(Skin skin, SkinCard view);
    }
}