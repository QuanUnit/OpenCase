using UnityEngine;

namespace Features.SlotMachine.Data
{
    public static class SlotRevealLayout
    {
        public static SlotRevealSize Calculate(Vector2 slotSize, float growScale, float infoWidth, float maxWidth, SlotRevealMode mode)
        {
            var height = slotSize.y * growScale;
            var mediaWidth = height * slotSize.x / slotSize.y;
            var width = Mathf.Min(mediaWidth + infoWidth, maxWidth);
            var viewportShift = -(width - slotSize.x) / 2f;

            return new SlotRevealSize(new Vector2(width, height), mediaWidth, viewportShift, mode);
        }
    }
}
