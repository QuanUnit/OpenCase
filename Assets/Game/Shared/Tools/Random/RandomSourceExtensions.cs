using System;
using System.Collections.Generic;
using QCore.Tools.Collections;

namespace Shared.Tools.Random
{
    public static class RandomSourceExtensions
    {
        public static T GetRandom<T>(this WeightedMap<T> map, IRandomSource random)
        {
            var entries = map.Entries;

            if (entries.Count == 0)
            {
                throw new InvalidOperationException("WeightedMap is empty.");
            }

            var totalWeight = 0f;

            foreach (var entry in entries)
            {
                totalWeight += entry.Value;
            }

            var point = random.Value() * totalWeight;
            var cumulative = 0f;

            foreach (var entry in entries)
            {
                cumulative += entry.Value;

                if (point < cumulative)
                {
                    return entry.Key;
                }
            }

            return entries[entries.Count - 1].Key;
        }

        public static T GetRandom<T>(this IReadOnlyList<T> list, IRandomSource random)
        {
            var index = random.Range(0, list.Count);

            return list[index];
        }

        public static void Shuffle<T>(this IList<T> list, IRandomSource random)
        {
            for (var index = list.Count - 1; index > 0; index--)
            {
                var swapIndex = random.Range(0, index + 1);

                (list[index], list[swapIndex]) = (list[swapIndex], list[index]);
            }
        }
    }
}
