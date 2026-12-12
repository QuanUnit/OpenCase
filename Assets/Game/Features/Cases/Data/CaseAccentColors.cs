using UnityEngine;

namespace Features.Cases.Data
{
    public static class CaseAccentColors
    {
        public static Color Resolve(Color accentColor, Color fallbackColor)
        {
            if (accentColor.a <= 0f)
            {
                return fallbackColor;
            }

            return accentColor;
        }
    }
}
