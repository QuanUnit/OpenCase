using Shared.Tools.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Shared.UI.Layout.Orientation
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Canvas), typeof(GraphicRaycaster))]
    public class OrientationOverlay : OrientationAdapter, IOrientationRefreshable
    {
        [SerializeField] private int _sortingOrder = 10;
        [SerializeField] private OrientationRectProfile _landscape = new OrientationRectProfile();

        public override void Apply(LayoutOrientation orientation)
        {
            var canvas = GetComponent<Canvas>();

            if (orientation == LayoutOrientation.Portrait)
            {
                canvas.overrideSorting = true;
                canvas.sortingOrder = _sortingOrder;
                CoverSafeArea(canvas);

                return;
            }

            canvas.overrideSorting = false;
            _landscape.Apply((RectTransform)transform);
        }

        public override void Capture(LayoutOrientation orientation)
        {
            if (orientation == LayoutOrientation.Portrait)
            {
                return;
            }

            _landscape.Capture((RectTransform)transform);
        }

        public void RefreshLayout(LayoutOrientation orientation, bool isOrientationChanged)
        {
            Apply(orientation);
        }

        private void CoverSafeArea(Canvas canvas)
        {
            var target = (RectTransform)transform;
            var parent = (RectTransform)target.parent;
            var root = (RectTransform)canvas.rootCanvas.transform;
            var safeArea = SafeAreaMath.GetNormalized(Screen.safeArea, new Vector2(Screen.width, Screen.height));

            var minimum = GetParentPoint(root, parent, safeArea.min);
            var maximum = GetParentPoint(root, parent, safeArea.max);
            var center = new Vector2(0.5f, 0.5f);

            target.anchorMin = center;
            target.anchorMax = center;
            target.pivot = center;
            target.sizeDelta = maximum - minimum;
            target.anchoredPosition = (minimum + maximum) * 0.5f - parent.rect.center;
        }

        private Vector2 GetParentPoint(RectTransform root, RectTransform parent, Vector2 normalizedPoint)
        {
            var rootPoint = root.rect.min + Vector2.Scale(root.rect.size, normalizedPoint);

            return parent.InverseTransformPoint(root.TransformPoint(rootPoint));
        }
    }
}
