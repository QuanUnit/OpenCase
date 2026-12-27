using System.Collections.Generic;
using QCore.UISystem.Panels;
using Features.Skins.Data;
using Features.OthersDrop.UI.Views;
using Shared.Tools.Pooling;
using Shared.UI.Layout.Orientation;
using UnityEngine;
using UnityEngine.Serialization;

namespace Features.OthersDrop.UI.Panels
{
    public class OthersDropBar : Panel, IOrientationRefreshable
    {
        [SerializeField] private OthersDropItem _itemPrefab;

        [FormerlySerializedAs("_viewport")]
        [SerializeField] private Transform _landscapeViewport;
        [SerializeField] private Transform _portraitViewport;

        [FormerlySerializedAs("_startPosition")]
        [SerializeField] private Transform _landscapeStartPosition;
        [SerializeField] private Transform _portraitStartPosition;

        [SerializeField] private Vector2 _landscapeItemSize = new Vector2(208f, 112f);
        [SerializeField] private Vector2 _portraitItemSize = new Vector2(170f, 108f);

        [SerializeField] private int _skinsHistorySize = 10;

        [SerializeField, Min(1)] private int _maximumAnimationSteps = 300;

        private const string RecalculateLayoutMessage = "RecalculateLayout";
        private const string AdvanceLayoutAnimationMessage = "Update";

        private Queue<OthersDropItem> _skinsHistory = new Queue<OthersDropItem>();
        private readonly List<Vector3> _itemPositions = new List<Vector3>();
        private ComponentPool<OthersDropItem> _itemsPool;
        private LayoutOrientation _orientation;
        private bool _isArrangementPending;

        private bool IsPortrait => _orientation == LayoutOrientation.Portrait;
        private Transform Viewport => IsPortrait == true ? _portraitViewport : _landscapeViewport;

        private void OnEnable()
        {
            var orientationRoot = GetComponentInParent<OrientationRoot>(true);

            if (orientationRoot != null)
            {
                _orientation = orientationRoot.Current;
            }

            _isArrangementPending = true;
        }

        private void LateUpdate()
        {
            if (_isArrangementPending == false)
            {
                return;
            }

            _isArrangementPending = false;
            ArrangeImmediately();
        }

        public void RefreshLayout(LayoutOrientation orientation, bool isOrientationChanged)
        {
            _orientation = orientation;
            ArrangeImmediately();
        }

        public void AddItem(Skin skin, ConfigureItemAction configureAction)
        {
            ClearHistoryIfOutOfSize();
            _itemsPool ??= new ComponentPool<OthersDropItem>(_itemPrefab, transform);

            var item = _itemsPool.Get(Viewport);
            var startPosition = IsPortrait == true ? _portraitStartPosition : _landscapeStartPosition;
            item.transform.SetPositionAndRotation(startPosition.position, startPosition.rotation);
            configureAction.Invoke(skin, item);
            _skinsHistory.Enqueue(item);

            Arrange();
        }

        private void Arrange()
        {
            var viewport = Viewport;
            var itemSize = IsPortrait == true ? _portraitItemSize : _landscapeItemSize;

            foreach (var item in _skinsHistory)
            {
                PlaceItem((RectTransform)item.transform, viewport, itemSize);
            }

            RecalculateLayout(viewport);
        }

        private void ArrangeImmediately()
        {
            if (Viewport.gameObject.activeInHierarchy == false)
            {
                Arrange();

                return;
            }

            Canvas.ForceUpdateCanvases();
            Arrange();
            FinishLayoutAnimation(Viewport);
        }

        private void PlaceItem(RectTransform item, Transform viewport, Vector2 itemSize)
        {
            if (item.parent != viewport)
            {
                item.SetParent(viewport, false);
            }

            item.sizeDelta = itemSize;

            if (IsPortrait == true)
            {
                item.SetAsFirstSibling();

                return;
            }

            item.SetAsLastSibling();
        }

        private void RecalculateLayout(Transform viewport)
        {
            if (viewport.gameObject.activeInHierarchy == false)
            {
                _isArrangementPending = true;

                return;
            }

            viewport.SendMessage(RecalculateLayoutMessage, SendMessageOptions.RequireReceiver);
        }

        private void FinishLayoutAnimation(Transform viewport)
        {
            for (var step = 0; step < _maximumAnimationSteps; step++)
            {
                CaptureItemPositions();
                viewport.SendMessage(AdvanceLayoutAnimationMessage, SendMessageOptions.RequireReceiver);

                if (HaveItemsMoved() == false)
                {
                    return;
                }
            }
        }

        private void CaptureItemPositions()
        {
            _itemPositions.Clear();

            foreach (var item in _skinsHistory)
            {
                _itemPositions.Add(item.transform.localPosition);
            }
        }

        private bool HaveItemsMoved()
        {
            var index = 0;

            foreach (var item in _skinsHistory)
            {
                if (item.transform.localPosition != _itemPositions[index])
                {
                    return true;
                }

                index++;
            }

            return false;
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
