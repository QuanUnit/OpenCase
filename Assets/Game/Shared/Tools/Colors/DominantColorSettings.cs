using System;
using UnityEngine;

namespace Shared.Tools.Colors
{
    [Serializable]
    public struct DominantColorSettings
    {
        public byte MinAlpha;
        public float MinValue;
        public float GreySaturation;
        [Min(1)] public int HueBucketDegrees;
        public float MinWeightShare;
        public byte TargetMaxChannel;

        public static DominantColorSettings Default => new DominantColorSettings
        {
            MinAlpha = 200,
            MinValue = 0.2f,
            GreySaturation = 0.18f,
            HueBucketDegrees = 20,
            MinWeightShare = 0.02f,
            TargetMaxChannel = 230,
        };
    }
}
