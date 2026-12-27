using UnityEngine;

namespace Shared.UI.Layout.Orientation
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public class OrientationRect : OrientationAdapter
    {
        [SerializeField] private OrientationRectProfile _landscape = new OrientationRectProfile();
        [SerializeField] private OrientationRectProfile _portrait = new OrientationRectProfile();

        public override void Apply(LayoutOrientation orientation)
        {
            GetProfile(orientation).Apply((RectTransform)transform);
        }

        public override void Capture(LayoutOrientation orientation)
        {
            GetProfile(orientation).Capture((RectTransform)transform);
        }

        private OrientationRectProfile GetProfile(LayoutOrientation orientation)
        {
            return orientation == LayoutOrientation.Portrait ? _portrait : _landscape;
        }
    }
}
