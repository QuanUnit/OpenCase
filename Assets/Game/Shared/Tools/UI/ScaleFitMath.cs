using UnityEngine;

namespace Shared.Tools.UI
{
    public static class ScaleFitMath
    {
        public static float Fit(float scale, Vector2 baseSize, Vector2 overflow)
        {
            var shrink = Mathf.Max(0f, overflow.x / baseSize.x, overflow.y / baseSize.y);

            return Mathf.Max(0f, scale - shrink);
        }
    }
}
