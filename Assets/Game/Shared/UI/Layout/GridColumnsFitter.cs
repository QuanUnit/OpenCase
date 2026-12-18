using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Shared.UI.Layout
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(GridLayoutGroup))]
    public class GridColumnsFitter : UIBehaviour
    {
        [SerializeField, Min(1)] private int _columnsCount = 2;

        private GridLayoutGroup _grid;

        protected override void OnEnable()
        {
            base.OnEnable();

            Fit();
        }

        protected override void OnRectTransformDimensionsChange()
        {
            base.OnRectTransformDimensionsChange();

            Fit();
        }

        private void Fit()
        {
            if (_grid == null)
            {
                _grid = GetComponent<GridLayoutGroup>();
            }

            _grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            _grid.constraintCount = _columnsCount;

            var width = ((RectTransform)transform).rect.width;
            var padding = _grid.padding.left + _grid.padding.right;
            var spacing = _grid.spacing.x * (_columnsCount - 1);
            var cellWidth = Mathf.Floor((width - padding - spacing) / _columnsCount);

            if (cellWidth <= 0f || Mathf.Approximately(cellWidth, _grid.cellSize.x) == true)
            {
                return;
            }

            _grid.cellSize = new Vector2(cellWidth, _grid.cellSize.y);
        }
    }
}
