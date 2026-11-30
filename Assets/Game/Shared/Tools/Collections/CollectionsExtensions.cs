using System;
using System.Collections.Generic;

namespace Shared.Tools.Collections
{
    public static class CollectionsExtensions
    {
        public static int IndexOfMax<T>(this IReadOnlyList<T> source, Func<T, float> selector)
        {
            var maxIndex = -1;
            var maxValue = float.MinValue;

            for (var index = 0; index < source.Count; index++)
            {
                var value = selector.Invoke(source[index]);

                if (maxIndex == -1 || value > maxValue)
                {
                    maxIndex = index;
                    maxValue = value;
                }
            }

            return maxIndex;
        }
    }
}