using System;
using UnityEngine;

namespace Features.Levels.Data
{
    [Serializable]
    public class LevelUpSizes
    {
        public float Badge => _badge;
        public float Glow => _glow;
        public float Title => _title;
        public float ButtonsGap => _buttonsGap;

        [SerializeField, Min(0f)] private float _badge;
        [SerializeField, Min(0f)] private float _glow;
        [SerializeField, Min(0f)] private float _title;
        [SerializeField, Min(0f)] private float _buttonsGap;
    }
}
