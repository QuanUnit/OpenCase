using UnityEngine;

namespace Shared.Tools.Drawing
{
    public static class InkTextureSize
    {
        public static Vector2Int Fit(int area, float aspect)
        {
            var width = Mathf.RoundToInt(Mathf.Sqrt(area * aspect));
            var height = Mathf.RoundToInt(Mathf.Sqrt(area / aspect));

            return new Vector2Int(width, height);
        }
    }
}
