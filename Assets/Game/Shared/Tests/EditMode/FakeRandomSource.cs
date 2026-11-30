using System.Collections.Generic;
using Shared.Tools.Random;

namespace Shared.Tests.EditMode
{
    public class FakeRandomSource : IRandomSource
    {
        private readonly Queue<float> _values = new Queue<float>();

        public float DefaultValue { get; set; }
        public float LastChance { get; private set; }
        public int RollsCount { get; private set; }

        public void Enqueue(float value)
        {
            _values.Enqueue(value);
        }

        public float Value()
        {
            if (_values.Count > 0)
            {
                return _values.Dequeue();
            }

            return DefaultValue;
        }

        public float Range(float min, float max)
        {
            return min + Value() * (max - min);
        }

        public int Range(int minInclusive, int maxExclusive)
        {
            return minInclusive;
        }

        public bool Roll(float chance)
        {
            RollsCount++;
            LastChance = chance;

            return Value() < chance;
        }
    }
}
