using System;
using Shared.Tools.Drawing;
using Shared.UI.Layout.Orientation;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Features.Contracts.UI.Panels
{
    public class SignaturePad : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler, IOrientationRefreshable
    {
        [SerializeField] private RawImage _surface;
        [SerializeField] private int _textureWidth = 512;
        [SerializeField] private int _textureHeight = 192;
        [SerializeField] private float _brushRadius = 5f;
        [SerializeField] private Color _inkColor = Color.black;
        [SerializeField] private Color _paperColor = Color.clear;

        private InkCanvas _canvas;
        private Texture2D _texture;
        private Color32[] _buffer;
        private Color32 _inkColor32;
        private Color32 _paperColor32;
        private Vector2 _previousPoint;
        private bool _isDrawing;
        private int _pointerId;

        public event Action<float> CoverageChanged;

        public float Coverage
        {
            get
            {
                EnsureInitialized();

                return _canvas.Coverage;
            }
        }

        private void Awake()
        {
            EnsureInitialized();
        }

        private void OnDisable()
        {
            _isDrawing = false;
        }

        private void EnsureInitialized()
        {
            if (_canvas != null)
            {
                return;
            }

            _inkColor32 = _inkColor;
            _paperColor32 = _paperColor;

            _texture = new Texture2D(_textureWidth, _textureHeight, TextureFormat.RGBA32, false);
            _texture.filterMode = FilterMode.Bilinear;
            _texture.wrapMode = TextureWrapMode.Clamp;

            CreateCanvas(_textureWidth, _textureHeight);

            _surface.texture = _texture;
        }

        private void CreateCanvas(int width, int height)
        {
            _canvas = new InkCanvas(width, height);
            _buffer = new Color32[width * height];

            Array.Fill(_buffer, _paperColor32);
            _texture.SetPixels32(_buffer);
            _texture.Apply(false);
        }

        private void FitTextureToField()
        {
            if (_canvas.InkedPixelsCount > 0)
            {
                return;
            }

            var size = GetTextureSize();

            if (size.x == _canvas.Width && size.y == _canvas.Height)
            {
                return;
            }

            _texture.Reinitialize(size.x, size.y);
            CreateCanvas(size.x, size.y);
        }

        private Vector2Int GetTextureSize()
        {
            var orientationRoot = GetComponentInParent<OrientationRoot>(true);
            var field = ((RectTransform)_surface.transform).rect;

            if (orientationRoot == null || orientationRoot.Current == LayoutOrientation.Landscape || field.width <= 0f || field.height <= 0f)
            {
                return new Vector2Int(_textureWidth, _textureHeight);
            }

            return InkTextureSize.Fit(_textureWidth * _textureHeight, field.width / field.height);
        }

        private void OnDestroy()
        {
            if (_texture != null)
            {
                Destroy(_texture);
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_isDrawing == true)
            {
                return;
            }

            EnsureInitialized();
            FitTextureToField();

            if (TryGetPoint(eventData, out var point) == false)
            {
                return;
            }

            _isDrawing = true;
            _pointerId = eventData.pointerId;
            _previousPoint = point;

            ApplyStroke(point, point);
        }

        public void OnDrag(PointerEventData eventData)
        {
            EnsureInitialized();

            if (_isDrawing == false || eventData.pointerId != _pointerId)
            {
                return;
            }

            if (TryGetPoint(eventData, out var point) == false)
            {
                return;
            }

            ApplyStroke(_previousPoint, point);

            _previousPoint = point;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId != _pointerId)
            {
                return;
            }

            _isDrawing = false;
        }

        public void RefreshLayout(LayoutOrientation orientation, bool isOrientationChanged)
        {
            if (isOrientationChanged == false)
            {
                return;
            }

            _isDrawing = false;
            Clear();
        }

        public void Clear()
        {
            EnsureInitialized();

            var countBefore = _canvas.InkedPixelsCount;

            _canvas.Clear();

            Array.Fill(_buffer, _paperColor32);
            _texture.SetPixels32(_buffer);
            _texture.Apply(false);

            if (countBefore == 0)
            {
                return;
            }

            CoverageChanged?.Invoke(_canvas.Coverage);
        }

        private bool TryGetPoint(PointerEventData eventData, out Vector2 point)
        {
            var rectTransform = (RectTransform)_surface.transform;

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, eventData.position, eventData.pressEventCamera, out var localPoint) == false)
            {
                point = default;

                return false;
            }

            var rect = rectTransform.rect;

            point = new Vector2(
                (localPoint.x - rect.xMin) / rect.width * _canvas.Width,
                (localPoint.y - rect.yMin) / rect.height * _canvas.Height);

            point.x = Mathf.Clamp(point.x, -_brushRadius, _canvas.Width + _brushRadius);
            point.y = Mathf.Clamp(point.y, -_brushRadius, _canvas.Height + _brushRadius);

            return true;
        }

        private void ApplyStroke(Vector2 from, Vector2 to)
        {
            var countBefore = _canvas.InkedPixelsCount;

            _canvas.DrawLine(from, to, _brushRadius);

            if (_canvas.InkedPixelsCount == countBefore)
            {
                return;
            }

            var minX = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(from.x, to.x) - _brushRadius));
            var maxX = Mathf.Min(_canvas.Width - 1, Mathf.CeilToInt(Mathf.Max(from.x, to.x) + _brushRadius));
            var minY = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(from.y, to.y) - _brushRadius));
            var maxY = Mathf.Min(_canvas.Height - 1, Mathf.CeilToInt(Mathf.Max(from.y, to.y) + _brushRadius));

            for (var y = minY; y <= maxY; y++)
            {
                for (var x = minX; x <= maxX; x++)
                {
                    if (_canvas.IsInked(x, y) == true)
                    {
                        _buffer[y * _canvas.Width + x] = _inkColor32;
                    }
                }
            }

            _texture.SetPixels32(_buffer);
            _texture.Apply(false);

            CoverageChanged?.Invoke(_canvas.Coverage);
        }
    }
}
