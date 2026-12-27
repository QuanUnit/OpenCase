namespace Shared.UI.Layout.Orientation
{
    public static class LayoutOrientationMath
    {
        public static LayoutOrientation Resolve(float width, float height, float portraitMaxAspect)
        {
            return width / height < portraitMaxAspect ? LayoutOrientation.Portrait : LayoutOrientation.Landscape;
        }
    }
}
