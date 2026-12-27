using UnityEngine;

namespace Shared.Tools.UI
{
    public static class SafeAreaMath
    {
        public static Rect GetNormalized(Rect safeArea, Vector2 screenSize)
        {
            return Rect.MinMaxRect(
                safeArea.xMin / screenSize.x,
                safeArea.yMin / screenSize.y,
                safeArea.xMax / screenSize.x,
                safeArea.yMax / screenSize.y);
        }
    }
}
