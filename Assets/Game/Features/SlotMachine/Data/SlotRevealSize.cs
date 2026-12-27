using UnityEngine;

namespace Features.SlotMachine.Data
{
    public readonly struct SlotRevealSize
    {
        public readonly Vector2 Size;
        public readonly float MediaWidth;
        public readonly float ViewportShift;
        public readonly SlotRevealMode Mode;

        public SlotRevealSize(Vector2 size, float mediaWidth, float viewportShift, SlotRevealMode mode)
        {
            Size = size;
            MediaWidth = mediaWidth;
            ViewportShift = viewportShift;
            Mode = mode;
        }
    }
}
