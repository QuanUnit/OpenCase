using UnityEngine;
using UnityEngine.UI;

namespace Shared.UI.Layout
{
    public static class ScrollGestures
    {
        public static ScrollRect FindParentScroll(Transform transform)
        {
            var parent = transform.parent;

            if (parent == null)
            {
                return null;
            }

            var parentScroll = parent.GetComponentInParent<ScrollRect>();

            if (parentScroll == null || parentScroll.isActiveAndEnabled == false)
            {
                return null;
            }

            return parentScroll;
        }

        public static bool IsVertical(Vector2 delta)
        {
            return Mathf.Abs(delta.y) > Mathf.Abs(delta.x);
        }
    }
}
