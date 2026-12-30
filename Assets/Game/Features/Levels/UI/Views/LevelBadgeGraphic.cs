using System.Collections.Generic;
using Features.Levels.Configs;
using Features.Levels.Data;
using Features.Levels.Services;
using Shared.Tools.Drawing;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Levels.UI.Views
{
    [RequireComponent(typeof(CanvasRenderer))]
    public class LevelBadgeGraphic : MaskableGraphic
    {
        private const float ViewSize = 100f;
        private const float MiterLimit = 4f;
        private const float GlossLightTop = 0.75f;
        private const float GlossLightEnd = 0.55f;
        private const float GlossShadowStart = 0.4f;
        private const float GlossShadowBottom = 0.45f;

        [SerializeField] private LevelBadgeConfig _config;
        [SerializeField, Min(1)] private int _level = 1;
        [SerializeField] private bool _isSmall;
        [SerializeField, Min(0f)] private float _edgeSoftness = 1f;

        private readonly LevelBadgeDrawing _drawing = new LevelBadgeDrawing();
        private readonly List<Vector2> _outline = new List<Vector2>();
        private readonly List<int> _triangles = new List<int>();
        private readonly List<Vector2> _clipped = new List<Vector2>();

        private bool _isMerging;
        private float _merge;

        public void SetLevel(int level)
        {
            _level = level;
            _isMerging = false;

            SetVerticesDirty();
        }

        public void SetMerge(float normalized)
        {
            _isMerging = normalized < 1f && _config.IsRoundLevel(_level) == true;
            _merge = normalized;

            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vertexHelper)
        {
            vertexHelper.Clear();

            if (_config == null)
            {
                return;
            }

            if (_isMerging == true)
            {
                LevelBadgeComposer.ComposeMerge(_config, _level, _merge, _drawing);
            }
            else
            {
                LevelBadgeComposer.Compose(_config, _level, _drawing);
            }

            var rect = rectTransform.rect;
            var unit = Mathf.Min(rect.width, rect.height) / ViewSize;

            if (unit <= 0f)
            {
                return;
            }

            var canvasScale = canvas == null ? 1f : canvas.scaleFactor;
            var softness = _edgeSoftness / (canvasScale * unit);
            var halfOutline = (_isSmall == true ? _config.SmallOutlineWidth : _config.OutlineWidth) * 0.5f;
            var gloss = LevelBadgeComposer.GetGloss(_config, _level);

            foreach (var shape in _drawing.Shapes)
            {
                AddShape(vertexHelper, shape, rect.center, unit, softness, halfOutline, gloss);
            }
        }

        private void AddShape(VertexHelper vertexHelper, LevelBadgeShape shape, Vector2 center, float unit, float softness, float halfOutline, float gloss)
        {
            if (shape.IsOutlined == true)
            {
                var outlineColor = _config.OutlineColor;
                outlineColor.a *= shape.Color.a;

                FillOutline(shape, halfOutline);
                AddPolygon(vertexHelper, outlineColor, center, unit, softness);
                FillOutline(shape, -halfOutline);
            }
            else
            {
                FillOutline(shape, 0f);
            }

            AddPolygon(vertexHelper, shape.Color, center, unit, softness);

            if (shape.IsGlossy == true && gloss > 0f)
            {
                AddGloss(vertexHelper, center, unit, gloss * shape.Color.a);
            }
        }

        private void FillOutline(LevelBadgeShape shape, float distance)
        {
            _outline.Clear();

            for (var index = 0; index < shape.PointsCount; index++)
            {
                _outline.Add(PolygonMath.GetOffsetPoint(_drawing.Points, shape.PointsStart, shape.PointsCount, index, distance, MiterLimit));
            }
        }

        private void AddPolygon(VertexHelper vertexHelper, Color shapeColor, Vector2 center, float unit, float softness)
        {
            var solidStart = vertexHelper.currentVertCount;
            var tinted = shapeColor * color;
            var transparent = tinted;
            transparent.a = 0f;

            foreach (var point in _outline)
            {
                AddVertex(vertexHelper, center + point * unit, tinted);
            }

            PolygonTriangulator.Triangulate(_outline, 0, _outline.Count, _triangles);

            for (var index = 0; index < _triangles.Count; index += 3)
            {
                vertexHelper.AddTriangle(solidStart + _triangles[index], solidStart + _triangles[index + 1], solidStart + _triangles[index + 2]);
            }

            var softStart = vertexHelper.currentVertCount;

            for (var index = 0; index < _outline.Count; index++)
            {
                var softPoint = PolygonMath.GetOffsetPoint(_outline, 0, _outline.Count, index, softness, MiterLimit);

                AddVertex(vertexHelper, center + softPoint * unit, transparent);
            }

            for (var index = 0; index < _outline.Count; index++)
            {
                var next = (index + 1) % _outline.Count;

                vertexHelper.AddTriangle(solidStart + index, solidStart + next, softStart + next);
                vertexHelper.AddTriangle(solidStart + index, softStart + next, softStart + index);
            }
        }

        private void AddGloss(VertexHelper vertexHelper, Vector2 center, float unit, float alpha)
        {
            var bottom = float.MaxValue;
            var top = float.MinValue;

            foreach (var point in _outline)
            {
                bottom = Mathf.Min(bottom, point.y);
                top = Mathf.Max(top, point.y);
            }

            var lightEnd = Mathf.Lerp(bottom, top, GlossLightEnd);
            var shadowStart = Mathf.Lerp(bottom, top, GlossShadowStart);

            for (var index = 0; index < _triangles.Count; index += 3)
            {
                AddGlossBand(vertexHelper, index, center, unit, lightEnd, top, Color.white, GlossLightTop * alpha);
                AddGlossBand(vertexHelper, index, center, unit, shadowStart, bottom, Color.black, GlossShadowBottom * alpha);
            }
        }

        private void AddGlossBand(VertexHelper vertexHelper, int triangleStart, Vector2 center, float unit, float transparentY, float opaqueY, Color bandColor, float alpha)
        {
            ClipTriangle(triangleStart, transparentY, Mathf.Sign(opaqueY - transparentY));

            if (_clipped.Count < 3)
            {
                return;
            }

            var start = vertexHelper.currentVertCount;

            foreach (var point in _clipped)
            {
                bandColor.a = Mathf.InverseLerp(transparentY, opaqueY, point.y) * alpha * color.a;

                AddVertex(vertexHelper, center + point * unit, bandColor);
            }

            for (var index = 1; index < _clipped.Count - 1; index++)
            {
                vertexHelper.AddTriangle(start, start + index, start + index + 1);
            }
        }

        private void ClipTriangle(int triangleStart, float limit, float direction)
        {
            _clipped.Clear();

            for (var index = 0; index < 3; index++)
            {
                var current = _outline[_triangles[triangleStart + index]];
                var next = _outline[_triangles[triangleStart + (index + 1) % 3]];
                var currentDistance = (current.y - limit) * direction;
                var nextDistance = (next.y - limit) * direction;

                if (currentDistance >= 0f)
                {
                    _clipped.Add(current);
                }

                if (currentDistance * nextDistance < 0f)
                {
                    _clipped.Add(Vector2.Lerp(current, next, currentDistance / (currentDistance - nextDistance)));
                }
            }
        }

        private void AddVertex(VertexHelper vertexHelper, Vector2 position, Color vertexColor)
        {
            vertexHelper.AddVert(position, vertexColor, Vector4.zero);
        }
    }
}
