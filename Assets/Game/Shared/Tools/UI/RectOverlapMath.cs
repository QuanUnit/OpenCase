namespace Shared.Tools.UI
{
    public static class RectOverlapMath
    {
        public static bool IsOverlapping(float minimum, float maximum, float otherMinimum, float otherMaximum)
        {
            return minimum < otherMaximum && maximum > otherMinimum;
        }
    }
}
