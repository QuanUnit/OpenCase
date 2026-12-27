using Features.Contracts.UI.Panels;
using NUnit.Framework;
using Shared.UI.Layout.Orientation;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Features.Contracts.Tests.EditMode
{
    public class SignaturePadTests
    {
        private const int TextureWidth = 64;
        private const int TextureHeight = 16;

        private GameObject _root;
        private OrientationRoot _orientationRoot;
        private RectTransform _field;
        private RawImage _surface;
        private SignaturePad _pad;
        private int _changesCount;
        private float _lastCoverage;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Root", typeof(RectTransform));
            _orientationRoot = _root.AddComponent<OrientationRoot>();

            var field = new GameObject("Pad", typeof(RectTransform), typeof(RawImage));
            field.transform.SetParent(_root.transform, false);
            _field = (RectTransform)field.transform;
            _field.sizeDelta = new Vector2(100f, 100f);
            _surface = field.GetComponent<RawImage>();
            _pad = field.AddComponent<SignaturePad>();

            var serializedPad = new SerializedObject(_pad);
            serializedPad.FindProperty("_surface").objectReferenceValue = _surface;
            serializedPad.FindProperty("_textureWidth").intValue = TextureWidth;
            serializedPad.FindProperty("_textureHeight").intValue = TextureHeight;
            serializedPad.FindProperty("_brushRadius").floatValue = 2f;
            serializedPad.ApplyModifiedPropertiesWithoutUndo();

            _changesCount = 0;
            _pad.CoverageChanged += CoverageChangeHandle;
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_surface.texture);
            Object.DestroyImmediate(_root);
        }

        [Test]
        public void Stroke_Landscape_KeepsSerializedTextureSize()
        {
            Draw(Vector2.zero);

            AssertTextureSize(TextureWidth, TextureHeight);
        }

        [Test]
        public void Stroke_Portrait_FitsTextureToField()
        {
            SetOrientation(LayoutOrientation.Portrait);

            Draw(Vector2.zero);

            AssertTextureSize(32, 32);
            Assert.Greater(_pad.Coverage, 0f);
        }

        [Test]
        public void Stroke_BackInLandscape_RestoresSerializedTextureSize()
        {
            SetOrientation(LayoutOrientation.Portrait);
            Draw(Vector2.zero);
            SetOrientation(LayoutOrientation.Landscape);
            _pad.RefreshLayout(LayoutOrientation.Landscape, true);

            Draw(Vector2.zero);

            AssertTextureSize(TextureWidth, TextureHeight);
        }

        [Test]
        public void RefreshLayout_OrientationChanged_WipesInkAndRaisesCoverageOnce()
        {
            Draw(Vector2.zero);
            _changesCount = 0;

            _pad.RefreshLayout(LayoutOrientation.Portrait, true);

            Assert.AreEqual(0f, _pad.Coverage);
            Assert.AreEqual(1, _changesCount);
            Assert.AreEqual(0f, _lastCoverage);
        }

        [Test]
        public void RefreshLayout_HeightOnly_KeepsInk()
        {
            SetOrientation(LayoutOrientation.Portrait);
            Draw(Vector2.zero);
            var coverage = _pad.Coverage;
            _changesCount = 0;

            _field.sizeDelta = new Vector2(100f, 50f);
            _pad.RefreshLayout(LayoutOrientation.Portrait, false);

            Assert.AreEqual(coverage, _pad.Coverage);
            Assert.AreEqual(0, _changesCount);
        }

        [Test]
        public void Stroke_PortraitWithInk_KeepsInkAfterFieldHeightChanged()
        {
            SetOrientation(LayoutOrientation.Portrait);
            Draw(new Vector2(-25f, 0f));
            var coverage = _pad.Coverage;

            _field.sizeDelta = new Vector2(100f, 50f);
            Draw(new Vector2(25f, 0f));

            AssertTextureSize(32, 32);
            Assert.Greater(_pad.Coverage, coverage);
        }

        [Test]
        public void RefreshLayout_OrientationChangedDuringStroke_EndsStroke()
        {
            var eventData = Press(Vector2.zero);

            _pad.RefreshLayout(LayoutOrientation.Portrait, true);
            eventData.position = new Vector2(30f, 0f);
            _pad.OnDrag(eventData);

            Assert.AreEqual(0f, _pad.Coverage);
        }

        [Test]
        public void Stroke_SecondPointer_AddsNoInkAndKeepsStroke()
        {
            var first = Press(Vector2.zero);
            var coverage = _pad.Coverage;
            var second = new PointerEventData(null)
            {
                pointerId = 1,
                position = new Vector2(30f, 30f),
            };

            _pad.OnPointerDown(second);
            _pad.OnDrag(second);
            _pad.OnPointerUp(second);

            Assert.AreEqual(coverage, _pad.Coverage);

            first.position = new Vector2(30f, 0f);
            _pad.OnDrag(first);

            Assert.Greater(_pad.Coverage, coverage);
        }

        private void Draw(Vector2 position)
        {
            var eventData = Press(position);

            _pad.OnPointerUp(eventData);
        }

        private PointerEventData Press(Vector2 position)
        {
            var eventData = new PointerEventData(null)
            {
                position = position,
            };

            _pad.OnPointerDown(eventData);

            return eventData;
        }

        private void SetOrientation(LayoutOrientation orientation)
        {
            typeof(OrientationRoot)
                .GetProperty(nameof(OrientationRoot.Current))
                .GetSetMethod(true)
                .Invoke(_orientationRoot, new object[] { orientation });
        }

        private void AssertTextureSize(int width, int height)
        {
            Assert.AreEqual(width, _surface.texture.width);
            Assert.AreEqual(height, _surface.texture.height);
        }

        private void CoverageChangeHandle(float coverage)
        {
            _changesCount++;
            _lastCoverage = coverage;
        }
    }
}
