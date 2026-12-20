using NUnit.Framework;
using Shared.Editor.UI;
using UnityEngine;

namespace Shared.Editor.Tests.EditMode
{
    public class UiSpritePainterTests
    {
        private const float Tolerance = 0.0001f;
        private const float NearZero = 0.05f;

        private static readonly Vector2 FrameSize = new Vector2(64f, 64f);

        [Test]
        public void GlassGlareAlpha_InsideFirstBand_IsOne()
        {
            var result = UiSpritePainter.GlassGlareAlpha(new Vector2(0.1f, 1f), 0.5f, 0.04f, 0.16f, 0.34f, 0.4f, 0.5f, 0.01f);

            Assert.AreEqual(1f, result, Tolerance);
        }

        [Test]
        public void GlassGlareAlpha_BetweenBands_IsZero()
        {
            var result = UiSpritePainter.GlassGlareAlpha(new Vector2(0.25f, 1f), 0.5f, 0.04f, 0.16f, 0.34f, 0.4f, 0.5f, 0.01f);

            Assert.AreEqual(0f, result, Tolerance);
        }

        [Test]
        public void GlassGlareAlpha_InsideSecondBand_IsSecondStrength()
        {
            var result = UiSpritePainter.GlassGlareAlpha(new Vector2(0.37f, 1f), 0.5f, 0.04f, 0.16f, 0.34f, 0.4f, 0.5f, 0.01f);

            Assert.AreEqual(0.5f, result, Tolerance);
        }

        [Test]
        public void GlassGlareAlpha_LowerRowsShiftBandsLeft()
        {
            var result = UiSpritePainter.GlassGlareAlpha(new Vector2(0f, 0.5f), 0.5f, 0.04f, 0.16f, 0.34f, 0.4f, 0.5f, 0.01f);

            Assert.AreEqual(0f, result, Tolerance);
        }

        [Test]
        public void RingAlpha_InsideThickness_IsOne()
        {
            var result = UiSpritePainter.RingAlpha(new Vector2(1.5f, 32f), FrameSize, 16f, 3f);

            Assert.AreEqual(1f, result, Tolerance);
        }

        [Test]
        public void RingAlpha_Center_IsZero()
        {
            var result = UiSpritePainter.RingAlpha(new Vector2(32f, 32f), FrameSize, 16f, 3f);

            Assert.AreEqual(0f, result, Tolerance);
        }

        [Test]
        public void RingAlpha_OutsideRoundedCorner_IsZero()
        {
            var result = UiSpritePainter.RingAlpha(new Vector2(0.5f, 0.5f), FrameSize, 16f, 3f);

            Assert.AreEqual(0f, result, Tolerance);
        }

        [Test]
        public void LinearGradientProgress_Angle160_StartsTopLeftEndsBottomRight()
        {
            var topLeft = UiSpritePainter.LinearGradientProgress(new Vector2(0f, 1f), 160f);
            var bottomRight = UiSpritePainter.LinearGradientProgress(new Vector2(1f, 0f), 160f);
            var topRight = UiSpritePainter.LinearGradientProgress(new Vector2(1f, 1f), 160f);

            Assert.AreEqual(0f, topLeft, Tolerance);
            Assert.AreEqual(1f, bottomRight, Tolerance);
            Assert.Greater(topRight, topLeft);
            Assert.Less(topRight, 0.5f);
        }

        [Test]
        public void ThreeStopRamp_HitsStops()
        {
            Assert.AreEqual(1f, UiSpritePainter.ThreeStopRamp(0f, 1f, 0.45f, 0.13f, 0.55f), Tolerance);
            Assert.AreEqual(0.13f, UiSpritePainter.ThreeStopRamp(0.45f, 1f, 0.45f, 0.13f, 0.55f), Tolerance);
            Assert.AreEqual(0.55f, UiSpritePainter.ThreeStopRamp(1f, 1f, 0.45f, 0.13f, 0.55f), Tolerance);
        }

        [Test]
        public void SheenAlpha_BrightAtStart_GoneAfterFadeEnd()
        {
            Assert.AreEqual(1f, UiSpritePainter.SheenAlpha(0f, 0.3f), Tolerance);
            Assert.AreEqual(0f, UiSpritePainter.SheenAlpha(0.3f, 0.3f), Tolerance);
            Assert.AreEqual(0f, UiSpritePainter.SheenAlpha(0.8f, 0.3f), Tolerance);
        }

        [Test]
        public void ScanlinesAlpha_PeriodFour()
        {
            Assert.AreEqual(1f, UiSpritePainter.ScanlinesAlpha(0, 4, 1), Tolerance);
            Assert.AreEqual(0f, UiSpritePainter.ScanlinesAlpha(1, 4, 1), Tolerance);
            Assert.AreEqual(0f, UiSpritePainter.ScanlinesAlpha(2, 4, 1), Tolerance);
            Assert.AreEqual(0f, UiSpritePainter.ScanlinesAlpha(3, 4, 1), Tolerance);
            Assert.AreEqual(1f, UiSpritePainter.ScanlinesAlpha(4, 4, 1), Tolerance);
            Assert.AreEqual(1f, UiSpritePainter.ScanlinesAlpha(60, 4, 1), Tolerance);
        }

        [Test]
        public void SparkleAlpha_CenterOne_DiagonalNearZero()
        {
            var center = UiSpritePainter.SparkleAlpha(Vector2.zero, 0.09f, 0.25f, 0.22f, 0.6f, 0.3f);
            var diagonal = UiSpritePainter.SparkleAlpha(new Vector2(0.5f, 0.5f), 0.09f, 0.25f, 0.22f, 0.6f, 0.3f);
            var onRay = UiSpritePainter.SparkleAlpha(new Vector2(0.5f, 0f), 0.09f, 0.25f, 0.22f, 0.6f, 0.3f);

            Assert.AreEqual(1f, center, Tolerance);
            Assert.Less(diagonal, NearZero);
            Assert.Greater(onRay, diagonal);
        }

        [Test]
        public void DashedRingAlpha_DashCenterOnStraightEdge_IsOne()
        {
            var result = UiSpritePainter.DashedRingAlpha(new Vector2(22f, 0.5f), new Vector2(56f, 56f), 16f, 2f, 8f, 4f);

            Assert.AreEqual(1f, result, Tolerance);
        }

        [Test]
        public void DashedRingAlpha_GapOnStraightEdge_IsZero()
        {
            var result = UiSpritePainter.DashedRingAlpha(new Vector2(16.5f, 0.5f), new Vector2(56f, 56f), 16f, 2f, 8f, 4f);

            Assert.AreEqual(0f, result, Tolerance);
        }

        [Test]
        public void EllipseLightAlpha_CenterOne_OutsideZero()
        {
            var center = UiSpritePainter.EllipseLightAlpha(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
            var outside = UiSpritePainter.EllipseLightAlpha(new Vector2(0.5f, 0f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));

            Assert.AreEqual(1f, center, Tolerance);
            Assert.AreEqual(0f, outside, Tolerance);
        }

        [Test]
        public void RaysAlpha_OnRayBrighterThanBetweenRays()
        {
            var period = 360f / 24f;
            var onRay = UiSpritePainter.RaysAlpha(Rotate(new Vector2(100f, 0f), period * 0.5f), 256f, 24, 1f / 3f, 0.12f, 0.98f, 0f);
            var betweenRays = UiSpritePainter.RaysAlpha(new Vector2(100f, 0f), 256f, 24, 1f / 3f, 0.12f, 0.98f, 0f);

            Assert.Greater(onRay, 0.5f);
            Assert.AreEqual(0f, betweenRays, Tolerance);
        }

        [Test]
        public void CardGlowAlpha_InsideZero_RimOne_FarOutsideZero()
        {
            var size = new Vector2(200f, 200f);
            var inside = UiSpritePainter.CardGlowAlpha(new Vector2(100f, 100f), size, 72f, 20f, 2f, 64f, 0.7f);
            var rim = UiSpritePainter.CardGlowAlpha(new Vector2(100f, 71f), size, 72f, 20f, 2f, 64f, 0.7f);
            var farOutside = UiSpritePainter.CardGlowAlpha(new Vector2(0.5f, 0.5f), size, 72f, 20f, 2f, 64f, 0.7f);

            Assert.AreEqual(0f, inside, Tolerance);
            Assert.AreEqual(1f, rim, Tolerance);
            Assert.AreEqual(0f, farOutside, Tolerance);
        }

        [Test]
        public void CardGlowAlpha_GlowFadesWithDistance()
        {
            var size = new Vector2(200f, 200f);
            var near = UiSpritePainter.CardGlowAlpha(new Vector2(100f, 62f), size, 72f, 20f, 2f, 64f, 0.7f);
            var far = UiSpritePainter.CardGlowAlpha(new Vector2(100f, 32f), size, 72f, 20f, 2f, 64f, 0.7f);

            Assert.Greater(near, far);
        }

        [Test]
        public void SoftDotAlpha_CoreOne_EdgeZero()
        {
            Assert.AreEqual(1f, UiSpritePainter.SoftDotAlpha(0.2f, 0.25f), Tolerance);
            Assert.AreEqual(0f, UiSpritePainter.SoftDotAlpha(1f, 0.25f), Tolerance);
        }

        [Test]
        public void ShockwaveAlpha_OnRadiusOne_FarOutsideZero()
        {
            var onRadius = UiSpritePainter.ShockwaveAlpha(100f, 100f, 3f, 24f, 12f, 0.45f);
            var farOutside = UiSpritePainter.ShockwaveAlpha(125f, 100f, 3f, 24f, 12f, 0.45f);

            Assert.AreEqual(1f, onRadius, Tolerance);
            Assert.AreEqual(0f, farOutside, Tolerance);
        }

        [Test]
        public void ScanBarAlpha_CenterOne_EdgeZero()
        {
            Assert.AreEqual(1f, UiSpritePainter.ScanBarAlpha(0f, 0.05f, 0.44f), Tolerance);
            Assert.AreEqual(0f, UiSpritePainter.ScanBarAlpha(1f, 0.05f, 0.44f), Tolerance);
        }

        [Test]
        public void LightBeamAlpha_TopCenterBright_OutsideTrapezoidZero()
        {
            var topCenter = UiSpritePainter.LightBeamAlpha(new Vector2(0.5f, 0.9f), 0.12f, 0.42f, 0.02f, 0.08f, 0.05f, 0.35f);
            var topSide = UiSpritePainter.LightBeamAlpha(new Vector2(0.1f, 0.9f), 0.12f, 0.42f, 0.02f, 0.08f, 0.05f, 0.35f);

            Assert.Greater(topCenter, 0.8f);
            Assert.AreEqual(0f, topSide, Tolerance);
        }

        private Vector2 Rotate(Vector2 vector, float degrees)
        {
            return Quaternion.Euler(0f, 0f, degrees) * vector;
        }
    }
}
