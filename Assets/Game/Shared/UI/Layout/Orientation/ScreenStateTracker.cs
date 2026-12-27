using UnityEngine;

namespace Shared.UI.Layout.Orientation
{
    public class ScreenStateTracker
    {
        private int _width;
        private int _height;
        private Rect _safeArea;

        public ScreenChange Track(int width, int height, Rect safeArea)
        {
            if (width == 0 || height == 0)
            {
                return ScreenChange.None;
            }

            var isSizeChanged = width != _width || height != _height;

            if (isSizeChanged == false && safeArea == _safeArea)
            {
                return ScreenChange.None;
            }

            _width = width;
            _height = height;
            _safeArea = safeArea;

            return isSizeChanged == true ? ScreenChange.Size : ScreenChange.SafeArea;
        }
    }
}
