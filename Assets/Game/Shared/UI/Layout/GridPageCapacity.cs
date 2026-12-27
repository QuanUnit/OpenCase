using System;
using Shared.Tools.Mathematics;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Shared.UI.Layout
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(GridLayoutGroup))]
    public class GridPageCapacity : UIBehaviour
    {
        public event Action<int> CapacityChanged;

        public int Capacity { get; private set; } = 1;
        public float MinCellWidth => _minCellWidth;

        [SerializeField, Min(0f)] private float _minCellWidth;

        private GridLayoutGroup _grid;
        private bool _isDirty;

        public void Configure(float minCellWidth)
        {
            _minCellWidth = minCellWidth;
            _isDirty = true;
        }

        protected override void Awake()
        {
            base.Awake();

            _grid = GetComponent<GridLayoutGroup>();
        }

        protected override void OnEnable()
        {
            base.OnEnable();

            _isDirty = true;
        }

        protected override void OnRectTransformDimensionsChange()
        {
            base.OnRectTransformDimensionsChange();

            _isDirty = true;
        }

        private void LateUpdate()
        {
            if (_isDirty == false)
            {
                return;
            }

            _isDirty = false;

            Recalculate();
        }

        private void Recalculate()
        {
            var rect = ((RectTransform)transform).rect;
            var padding = _grid.padding;

            var minimumWidth = _minCellWidth > 0f ? _minCellWidth : _grid.cellSize.x;
            var columns = GridCapacity.CountFitting(rect.width, minimumWidth, _grid.spacing.x, padding.left, padding.right);
            var rows = GridCapacity.CountFitting(rect.height, _grid.cellSize.y, _grid.spacing.y, padding.top, padding.bottom);

            _grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            _grid.constraintCount = columns;

            if (_minCellWidth > 0f)
            {
                StretchCells(rect.width, columns);
            }

            var capacity = columns * rows;

            if (capacity == Capacity)
            {
                return;
            }

            Capacity = capacity;
            CapacityChanged?.Invoke(Capacity);
        }

        private void StretchCells(float width, int columns)
        {
            var padding = _grid.padding;
            var cellWidth = GridCapacity.GetCellSize(width, columns, _grid.spacing.x, padding.left, padding.right);

            if (cellWidth <= 0f)
            {
                return;
            }

            _grid.cellSize = new Vector2(cellWidth, _grid.cellSize.y);
        }
    }
}
