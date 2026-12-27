using Shared.Tools.Mathematics;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Shared.UI.Layout
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(GridLayoutGroup))]
    public class GridColumnsFitter : UIBehaviour
    {
        public int ColumnsCount => _columnsCount;
        public float MinCellWidth => _minCellWidth;

        [SerializeField, Min(0)] private int _columnsCount = 2;
        [SerializeField, Min(0f)] private float _minCellWidth;

        private GridLayoutGroup _grid;

        public void Configure(int columnsCount, float minCellWidth)
        {
            _columnsCount = columnsCount;
            _minCellWidth = minCellWidth;

            if (isActiveAndEnabled == false)
            {
                return;
            }

            Fit();
        }

        protected override void OnEnable()
        {
            base.OnEnable();

            Fit();
        }

        protected override void OnRectTransformDimensionsChange()
        {
            base.OnRectTransformDimensionsChange();

            if (isActiveAndEnabled == false)
            {
                return;
            }

            Fit();
        }

        private void Fit()
        {
            if (_grid == null)
            {
                _grid = GetComponent<GridLayoutGroup>();
            }

            var width = ((RectTransform)transform).rect.width;
            var padding = _grid.padding;
            var spacing = _grid.spacing.x;
            var columnsCount = _columnsCount > 0
                ? _columnsCount
                : GridCapacity.CountFitting(width, _minCellWidth, spacing, padding.left, padding.right);

            _grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            _grid.constraintCount = columnsCount;

            var cellWidth = GridCapacity.GetCellSize(width, columnsCount, spacing, padding.left, padding.right);

            if (cellWidth <= 0f || Mathf.Approximately(cellWidth, _grid.cellSize.x) == true)
            {
                return;
            }

            _grid.cellSize = new Vector2(cellWidth, _grid.cellSize.y);
        }
    }
}
