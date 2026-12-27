using UnityEngine;
using UnityEngine.UI;

namespace Shared.UI.Layout
{
    public class AxisLayoutGroup : HorizontalOrVerticalLayoutGroup
    {
        public RectTransform.Axis Axis
        {
            get => _axis;
            set => SetProperty(ref _axis, value);
        }

        [SerializeField] private RectTransform.Axis _axis;

        private bool IsVertical => _axis == RectTransform.Axis.Vertical;

        public override void CalculateLayoutInputHorizontal()
        {
            base.CalculateLayoutInputHorizontal();

            CalcAlongAxis(0, IsVertical);
        }

        public override void CalculateLayoutInputVertical()
        {
            CalcAlongAxis(1, IsVertical);
        }

        public override void SetLayoutHorizontal()
        {
            SetChildrenAlongAxis(0, IsVertical);
        }

        public override void SetLayoutVertical()
        {
            SetChildrenAlongAxis(1, IsVertical);
        }
    }
}
