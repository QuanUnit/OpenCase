using UnityEngine;
using UnityEngine.UI;

namespace Shared.UI.Effects
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Graphic))]
    public class UiGradient : BaseMeshEffect
    {
        public const string RadialShaderName = "OpenCase/UI/RadialGradient";

        [SerializeField] private UiGradientShape _shape = UiGradientShape.Linear;
        [SerializeField] private Color _startColor = Color.white;
        [SerializeField] private Color _endColor = new Color(1f, 1f, 1f, 0f);
        [SerializeField, Range(0f, 360f)] private float _angle;
        [SerializeField] private Vector2 _center = new Vector2(0.5f, 0.5f);
        [SerializeField] private Vector2 _radius = new Vector2(0.5f, 0.5f);

        public override void ModifyMesh(VertexHelper vertexHelper)
        {
            if (IsActive() == false)
            {
                return;
            }

            var rect = graphic.rectTransform.rect;

            if (_shape == UiGradientShape.Linear)
            {
                ApplyLinear(vertexHelper, rect);
            }
            else
            {
                ApplyRadial(vertexHelper, rect);
            }
        }

        private void ApplyLinear(VertexHelper vertexHelper, Rect rect)
        {
            var radians = _angle * Mathf.Deg2Rad;
            var direction = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
            var length = Mathf.Abs(direction.x) * rect.width + Mathf.Abs(direction.y) * rect.height;
            var centerProjection = Vector2.Dot(rect.center, direction);
            var vertex = new UIVertex();

            for (var index = 0; index < vertexHelper.currentVertCount; index++)
            {
                vertexHelper.PopulateUIVertex(ref vertex, index);

                var progress = 0f;

                if (length > 0f)
                {
                    var projection = Vector2.Dot(vertex.position, direction) - centerProjection;
                    progress = Mathf.Clamp01(0.5f + projection / length);
                }

                vertex.color = (Color)vertex.color * Color.LerpUnclamped(_startColor, _endColor, progress);
                vertexHelper.SetUIVertex(vertex, index);
            }
        }

        private void ApplyRadial(VertexHelper vertexHelper, Rect rect)
        {
            var center = rect.min + Vector2.Scale(rect.size, _center);
            var radius = Vector2.Scale(rect.size, _radius);
            var vertex = new UIVertex();

            for (var index = 0; index < vertexHelper.currentVertCount; index++)
            {
                vertexHelper.PopulateUIVertex(ref vertex, index);

                var offset = (Vector2)vertex.position - center;

                vertex.color = (Color)vertex.color * _startColor;
                vertex.uv0 = new Vector4(Divide(offset.x, radius.x), Divide(offset.y, radius.y), 0f, 0f);
                vertexHelper.SetUIVertex(vertex, index);
            }
        }

        private float Divide(float value, float divider)
        {
            if (divider == 0f)
            {
                return 0f;
            }

            return value / divider;
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();

            if (_shape != UiGradientShape.Radial)
            {
                return;
            }

            var material = GetComponent<Graphic>().material;
            var hasRadialShader = material != null && material.shader != null && material.shader.name == RadialShaderName;

            if (hasRadialShader == false)
            {
                Debug.LogWarning($"{nameof(UiGradient)} on '{name}': Radial shape needs a material with shader '{RadialShaderName}'.", this);
            }
        }
#endif
    }
}
