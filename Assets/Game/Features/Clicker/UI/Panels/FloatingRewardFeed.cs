using System.Collections.Generic;
using DG.Tweening;
using Shared.Tools.Pooling;
using TMPro;
using UnityEngine;

namespace Features.Clicker.UI.Panels
{
    [DisallowMultipleComponent]
    public class FloatingRewardFeed : MonoBehaviour
    {
        [SerializeField] private TMP_Text _template;
        [SerializeField] private RectTransform _container;
        [SerializeField] private Vector2 _startPosition;
        [SerializeField] private float _horizontalSpread = 64f;
        [SerializeField] private float _riseDistance = 120f;
        [SerializeField] private float _duration = 0.8f;
        [SerializeField, Range(0f, 1f)] private float _fadeDelayShare = 0.4f;
        [SerializeField] private Ease _riseEase = Ease.OutCubic;
        [SerializeField] private Ease _fadeEase = Ease.InQuad;

        private ComponentPool<TMP_Text> _itemsPool;
        private readonly Dictionary<TMP_Text, Tween> _activeItems = new Dictionary<TMP_Text, Tween>();

        private void OnDisable()
        {
            foreach (var pair in _activeItems)
            {
                pair.Value.Kill();
                _itemsPool.Release(pair.Key);
            }

            _activeItems.Clear();
        }

        public void Spawn(string text)
        {
            var item = TakeItem();
            var rect = item.rectTransform;
            var offsetX = Random.Range(-_horizontalSpread, _horizontalSpread);
            var startPosition = _startPosition + new Vector2(offsetX, 0f);
            var fadeDelay = _duration * _fadeDelayShare;

            item.SetText(text);
            item.alpha = 1f;
            rect.anchoredPosition = startPosition;

            var tween = DOTween.Sequence()
                .Append(DOVirtual.Float(0f, _riseDistance, _duration, offset => rect.anchoredPosition = startPosition + new Vector2(0f, offset)).SetEase(_riseEase))
                .Insert(fadeDelay, DOVirtual.Float(1f, 0f, _duration - fadeDelay, alpha => item.alpha = alpha).SetEase(_fadeEase))
                .SetUpdate(true)
                .SetLink(gameObject)
                .OnComplete(() => ReturnItem(item));

            _activeItems.Add(item, tween);
        }

        private TMP_Text TakeItem()
        {
            _itemsPool ??= new ComponentPool<TMP_Text>(_template, _container);

            return _itemsPool.Get(_container);
        }

        private void ReturnItem(TMP_Text item)
        {
            _activeItems.Remove(item);
            _itemsPool.Release(item);
        }
    }
}
