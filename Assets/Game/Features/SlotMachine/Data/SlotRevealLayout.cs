using UnityEngine;

namespace Features.SlotMachine.Data
{
    public static class SlotRevealLayout
    {
        public static SlotRevealSize Calculate(Vector2 slotSize, float growScale, float infoWidth, float maxWidth, SlotRevealMode mode)
        {
            var isRow = mode == SlotRevealMode.PortraitRow;
            var height = isRow == true ? slotSize.y : slotSize.y * growScale;
            var mediaWidth = height * slotSize.x / slotSize.y;
            var width = mode == SlotRevealMode.Landscape ? Mathf.Min(mediaWidth + infoWidth, maxWidth) : maxWidth;
            var viewportShift = -(width - slotSize.x) / 2f;

            return new SlotRevealSize(new Vector2(width, height), mediaWidth, viewportShift, mode);
        }
    }
}
