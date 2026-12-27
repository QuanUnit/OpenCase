using NUnit.Framework;
using Shared.UI.Effects;
using Shared.UI.Layout.Orientation;
using UnityEngine;

namespace Shared.Tests.EditMode
{
    public class OrientationBurstTests
    {
        private GameObject _target;

        [SetUp]
        public void SetUp()
        {
            _target = new GameObject("Burst", typeof(RectTransform));
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_target);
        }

        [Test]
        public void Apply_PortraitThenLandscape_SwitchesAndRestoresEmission()
        {
            var burst = _target.AddComponent<MoneyBurst>();
            var adapter = _target.AddComponent<OrientationBurst>();
            SetEmission(burst, 140f, 70f, new Vector2(260f, 460f));
            adapter.Capture(LayoutOrientation.Landscape);
            SetEmission(burst, 190f, 35f, new Vector2(200f, 400f));
            adapter.Capture(LayoutOrientation.Portrait);

            adapter.Apply(LayoutOrientation.Landscape);
            AssertEmission(burst, 140f, 70f, new Vector2(260f, 460f));

            adapter.Apply(LayoutOrientation.Portrait);
            AssertEmission(burst, 190f, 35f, new Vector2(200f, 400f));
        }

        private void SetEmission(MoneyBurst burst, float spawnRadius, float spreadAngle, Vector2 speedRange)
        {
            burst.SpawnRadius = spawnRadius;
            burst.SpreadAngle = spreadAngle;
            burst.SpeedRange = speedRange;
        }

        private void AssertEmission(MoneyBurst burst, float spawnRadius, float spreadAngle, Vector2 speedRange)
        {
            Assert.AreEqual(spawnRadius, burst.SpawnRadius);
            Assert.AreEqual(spreadAngle, burst.SpreadAngle);
            Assert.AreEqual(speedRange, burst.SpeedRange);
        }
    }
}
