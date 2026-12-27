using UnityEngine;

namespace Shared.UI.Layout.Orientation
{
    public abstract class OrientationAdapter : MonoBehaviour
    {
        private OrientationRoot _root;

        public abstract void Apply(LayoutOrientation orientation);

        public abstract void Capture(LayoutOrientation orientation);

        protected virtual void OnEnable()
        {
            _root = GetComponentInParent<OrientationRoot>(true);

            if (_root == null)
            {
                return;
            }

            _root.Changed += OrientationChangedHandle;
            Apply(_root.Current);
        }

        protected virtual void OnDisable()
        {
            if (_root == null)
            {
                return;
            }

            _root.Changed -= OrientationChangedHandle;
        }

        protected virtual void Reset()
        {
            Capture(LayoutOrientation.Landscape);
            Capture(LayoutOrientation.Portrait);
        }

        private void OrientationChangedHandle(LayoutOrientation orientation)
        {
            Apply(orientation);
        }
    }
}
