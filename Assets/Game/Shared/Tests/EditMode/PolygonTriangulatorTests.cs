using System.Collections.Generic;
using NUnit.Framework;
using Shared.Tools.Drawing;
using UnityEngine;

namespace Shared.Tests.EditMode
{
    public class PolygonTriangulatorTests
    {
        private const float Tolerance = 0.001f;

        private readonly List<int> _indices = new List<int>();

        [Test]
        public void Triangulate_ConcavePolygon_AreaMatches()
        {
            var star = CreateStar(5, 10f, 4f);

            PolygonTriangulator.Triangulate(star, 0, star.Count, _indices);

            Assert.AreEqual((star.Count - 2) * 3, _indices.Count);
            Assert.AreEqual(Mathf.Abs(PolygonMath.GetSignedArea(star, 0, star.Count)), GetTrianglesArea(star), Tolerance);
        }

        [Test]
        public void Triangulate_ClockwiseAndCounterClockwise_BothWork()
        {
            var chevron = new List<Vector2>() { new Vector2(-2f, 0f), new Vector2(0f, 1f), new Vector2(2f, 0f), new Vector2(2f, 1f), new Vector2(0f, 2f), new Vector2(-2f, 1f) };
            var area = Mathf.Abs(PolygonMath.GetSignedArea(chevron, 0, chevron.Count));

            PolygonTriangulator.Triangulate(chevron, 0, chevron.Count, _indices);
            Assert.AreEqual(area, GetTrianglesArea(chevron), Tolerance);

            chevron.Reverse();

            PolygonTriangulator.Triangulate(chevron, 0, chevron.Count, _indices);
            Assert.AreEqual(area, GetTrianglesArea(chevron), Tolerance);
        }

        [Test]
        public void Triangulate_WithStart_ReturnsAbsoluteIndices()
        {
            var points = new List<Vector2>() { Vector2.zero, Vector2.zero, Vector2.up, Vector2.one };

            PolygonTriangulator.Triangulate(points, 1, 3, _indices);

            Assert.That(_indices, Is.EquivalentTo(new[] { 1, 2, 3 }));
        }

        [Test]
        public void GetOffsetPoint_Square_MovesCornerOutsideForBothOrientations()
        {
            var square = new List<Vector2>() { Vector2.zero, Vector2.right, Vector2.one, Vector2.up };

            Assert.That(Vector2.Distance(new Vector2(2f, 2f), PolygonMath.GetOffsetPoint(square, 0, 4, 2, 1f, 4f)), Is.LessThan(Tolerance));

            square.Reverse();

            Assert.That(Vector2.Distance(new Vector2(2f, 2f), PolygonMath.GetOffsetPoint(square, 0, 4, 1, 1f, 4f)), Is.LessThan(Tolerance));
        }

        private float GetTrianglesArea(IReadOnlyList<Vector2> points)
        {
            var area = 0f;

            for (var index = 0; index < _indices.Count; index += 3)
            {
                var first = points[_indices[index]];
                var second = points[_indices[index + 1]];
                var third = points[_indices[index + 2]];

                area += Mathf.Abs(PolygonMath.Cross(second - first, third - first)) * 0.5f;
            }

            return area;
        }

        private List<Vector2> CreateStar(int raysCount, float outerRadius, float innerRadius)
        {
            var points = new List<Vector2>();

            for (var index = 0; index < raysCount * 2; index++)
            {
                var angle = Mathf.PI * index / raysCount;
                var radius = index % 2 == 0 ? outerRadius : innerRadius;

                points.Add(new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * radius);
            }

            return points;
        }
    }
}
