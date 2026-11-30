namespace Shared.Tools.Random
{
    public interface IRandomSource
    {
        public float Value();

        public float Range(float min, float max);

        public int Range(int minInclusive, int maxExclusive);

        public bool Roll(float chance);
    }
}
