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

        private GridLayoutGroup _grid;
        private bool _isDirty;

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

            var columns = GridCapacity.CountFitting(rect.width, _grid.cellSize.x, _grid.spacing.x, padding.left, padding.right);
            var rows = GridCapacity.CountFitting(rect.height, _grid.cellSize.y, _grid.spacing.y, padding.top, padding.bottom);

            _grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            _grid.constraintCount = columns;

            var capacity = columns * rows;

            if (capacity == Capacity)
            {
                return;
            }

            Capacity = capacity;
            CapacityChanged?.Invoke(Capacity);
        }
    }
}
