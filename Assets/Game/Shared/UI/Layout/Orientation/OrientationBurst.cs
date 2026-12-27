using System;
using Shared.UI.Effects;
using UnityEngine;

namespace Shared.UI.Layout.Orientation
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(MoneyBurst))]
    public class OrientationBurst : OrientationAdapter
    {
        [SerializeField] private Profile _landscape = new Profile();
        [SerializeField] private Profile _portrait = new Profile();

        public override void Apply(LayoutOrientation orientation)
        {
            var burst = GetComponent<MoneyBurst>();
            var profile = GetProfile(orientation);

            burst.SpawnRadius = profile.SpawnRadius;
            burst.SpreadAngle = profile.SpreadAngle;
            burst.SpeedRange = profile.SpeedRange;
        }

        public override void Capture(LayoutOrientation orientation)
        {
            var burst = GetComponent<MoneyBurst>();
            var profile = GetProfile(orientation);

            profile.SpawnRadius = burst.SpawnRadius;
            profile.SpreadAngle = burst.SpreadAngle;
            profile.SpeedRange = burst.SpeedRange;
        }

        private Profile GetProfile(LayoutOrientation orientation)
        {
            return orientation == LayoutOrientation.Portrait ? _portrait : _landscape;
        }

        [Serializable]
        private class Profile
        {
            public float SpawnRadius;
            public float SpreadAngle;
            public Vector2 SpeedRange;
        }
    }
}
