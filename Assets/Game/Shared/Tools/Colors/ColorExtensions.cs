using UnityEngine;

namespace Shared.Tools.Colors
{
    public static class ColorExtensions
    {
        public static Color WithAlpha(this Color color, float alpha)
        {
            color.a = alpha;

            return color;
        }
    }
}
