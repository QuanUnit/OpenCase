using System;
using UnityEngine;
using UnityEngine.UI;

namespace Shared.UI.Layout.Orientation
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(GridLayoutGroup))]
    public class OrientationGrid : OrientationAdapter
    {
        [SerializeField] private Profile _landscape = new Profile();
        [SerializeField] private Profile _portrait = new Profile();

        public override void Apply(LayoutOrientation orientation)
        {
            var grid = GetComponent<GridLayoutGroup>();
            var profile = GetProfile(orientation);

            grid.cellSize = profile.CellSize;
            grid.spacing = profile.Spacing;
            grid.padding = new RectOffset(profile.PaddingLeft, profile.PaddingRight, profile.PaddingTop, profile.PaddingBottom);
            grid.constraint = profile.Constraint;
            grid.constraintCount = profile.ConstraintCount;

            if (TryGetComponent(out GridColumnsFitter columnsFitter) == true)
            {
                columnsFitter.enabled = profile.IsColumnsFitterEnabled;
                columnsFitter.Configure(profile.ColumnsCount, profile.MinCellWidth);
            }

            if (TryGetComponent(out GridPageCapacity pageCapacity) == true)
            {
                pageCapacity.Configure(profile.MinCellWidth);
            }
        }

        public override void Capture(LayoutOrientation orientation)
        {
            var grid = GetComponent<GridLayoutGroup>();
            var profile = GetProfile(orientation);

            profile.CellSize = grid.cellSize;
            profile.Spacing = grid.spacing;
            profile.PaddingLeft = grid.padding.left;
            profile.PaddingRight = grid.padding.right;
            profile.PaddingTop = grid.padding.top;
            profile.PaddingBottom = grid.padding.bottom;
            profile.Constraint = grid.constraint;
            profile.ConstraintCount = grid.constraintCount;

            if (TryGetComponent(out GridPageCapacity pageCapacity) == true)
            {
                profile.MinCellWidth = pageCapacity.MinCellWidth;
            }

            if (TryGetComponent(out GridColumnsFitter columnsFitter) == true)
            {
                profile.IsColumnsFitterEnabled = columnsFitter.enabled;
                profile.ColumnsCount = columnsFitter.ColumnsCount;
                profile.MinCellWidth = columnsFitter.MinCellWidth;
            }
        }

        private Profile GetProfile(LayoutOrientation orientation)
        {
            return orientation == LayoutOrientation.Portrait ? _portrait : _landscape;
        }

        [Serializable]
        private class Profile
        {
            public Vector2 CellSize;
            public Vector2 Spacing;
            public int PaddingLeft;
            public int PaddingRight;
            public int PaddingTop;
            public int PaddingBottom;
            public GridLayoutGroup.Constraint Constraint;
            public int ConstraintCount;
            public int ColumnsCount;
            public float MinCellWidth;
            public bool IsColumnsFitterEnabled;
        }
    }
}
