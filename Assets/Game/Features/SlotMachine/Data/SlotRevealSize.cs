using UnityEngine;

namespace Features.SlotMachine.Data
{
    public readonly struct SlotRevealSize
    {
        public readonly Vector2 Size;
        public readonly float MediaWidth;
        public readonly float ViewportShift;

        public SlotRevealSize(Vector2 size, float mediaWidth, float viewportShift)
        {
            Size = size;
            MediaWidth = mediaWidth;
            ViewportShift = viewportShift;
        }
    }
}
