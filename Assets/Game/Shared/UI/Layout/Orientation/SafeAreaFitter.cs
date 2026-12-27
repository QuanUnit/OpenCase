using Shared.Tools.UI;
using UnityEngine;

namespace Shared.UI.Layout.Orientation
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public class SafeAreaFitter : OrientationAdapter, ISafeAreaRefreshable
    {
        [SerializeField] private OrientationRectProfile _landscape = new OrientationRectProfile();

        public override void Apply(LayoutOrientation orientation)
        {
            var target = (RectTransform)transform;

            if (orientation == LayoutOrientation.Landscape)
            {
                _landscape.Apply(target);

                return;
            }

            var safeArea = SafeAreaMath.GetNormalized(Screen.safeArea, new Vector2(Screen.width, Screen.height));

            target.anchorMin = safeArea.min;
            target.anchorMax = safeArea.max;
            target.offsetMin = Vector2.zero;
            target.offsetMax = Vector2.zero;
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
    }
}
