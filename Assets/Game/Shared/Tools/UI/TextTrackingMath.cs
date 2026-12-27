using UnityEngine;

namespace Shared.Tools.UI
{
    public static class TextTrackingMath
    {
        public static float GetFontSize(float minSize, float maxSize, float widthAtMaxSize, float availableWidth)
        {
            if (widthAtMaxSize <= availableWidth)
            {
                return maxSize;
            }

            return Mathf.Max(minSize, maxSize * availableWidth / widthAtMaxSize);
        }

        public static float GetStartSpacing(float fromSpacing, float toSpacing, float widthAtFrom, float widthAtTo, float availableWidth)
        {
            if (widthAtFrom <= availableWidth)
            {
                return fromSpacing;
            }

            var share = (availableWidth - widthAtTo) / (widthAtFrom - widthAtTo);

            return Mathf.Lerp(toSpacing, fromSpacing, share);
        }
    }
}
