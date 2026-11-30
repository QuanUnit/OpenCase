namespace Shared.Tools.Random
{
    public class UnityRandomSource : IRandomSource
    {
        public float Value()
        {
            var value = UnityEngine.Random.value;

            while (value >= 1f)
            {
                value = UnityEngine.Random.value;
            }

            return value;
        }

        public float Range(float min, float max)
        {
            return UnityEngine.Random.Range(min, max);
        }

        public int Range(int minInclusive, int maxExclusive)
        {
            return UnityEngine.Random.Range(minInclusive, maxExclusive);
        }

        public bool Roll(float chance)
        {
            return Value() < chance;
        }
    }
}
