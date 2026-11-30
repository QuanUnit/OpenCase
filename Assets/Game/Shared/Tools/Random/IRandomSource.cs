namespace Shared.Tools.Random
{
    public interface IRandomSource
    {
        float Value();

        float Range(float min, float max);

        int Range(int minInclusive, int maxExclusive);

        bool Roll(float chance);
    }
}
