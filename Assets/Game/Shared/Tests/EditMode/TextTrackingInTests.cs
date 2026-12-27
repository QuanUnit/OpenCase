using System.Reflection;
using NUnit.Framework;
using Shared.UI.Effects;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace Shared.Tests.EditMode
{
    public class TextTrackingInTests
    {
        private const float FromSpacing = 40f;
        private const float ToSpacing = 6f;
        private const float MaximumSize = 64f;

        private GameObject _root;
        private TextMeshProUGUI _text;
        private TextTrackingIn _tracking;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Root", typeof(RectTransform), typeof(Canvas));

            var title = new GameObject("Title", typeof(RectTransform));
            title.transform.SetParent(_root.transform, false);
            _text = title.AddComponent<TextMeshProUGUI>();
            _text.textWrappingMode = TextWrappingModes.NoWrap;
            _text.fontSize = 20f;
            _tracking = title.AddComponent<TextTrackingIn>();

            var serialized = new SerializedObject(_tracking);
            serialized.FindProperty("_text").objectReferenceValue = _text;
            serialized.FindProperty("_fromSpacing").floatValue = FromSpacing;
            serialized.FindProperty("_toSpacing").floatValue = ToSpacing;
            serialized.FindProperty("_minFontSize").floatValue = 20f;
            serialized.FindProperty("_maxFontSize").floatValue = MaximumSize;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_root);
        }

        [Test]
        public void Refit_LongTitle_KeepsSizeConstantAndLineInsideWidth()
        {
            Prepare("INDUSTRIAL GRADE", 598f);
            var size = _text.fontSize;

            Assert.Less(size, MaximumSize);

            foreach (var progress in new[] { 0f, 0.25f, 0.5f, 0.75f, 1f })
            {
                Apply(progress);

                Assert.AreEqual(size, _text.fontSize, 0.001f);
                Assert.LessOrEqual(_text.GetPreferredValues(_text.text).x, 599f);
            }
        }

        [Test]
        public void Refit_LongTitle_LimitsStartSpacing()
        {
            Prepare("INDUSTRIAL GRADE", 598f);
            Apply(0f);

            Assert.Less(_text.characterSpacing, FromSpacing);
            Assert.GreaterOrEqual(_text.characterSpacing, ToSpacing);
        }

        [Test]
        public void Refit_ShortTitle_KeepsSizeAndStartSpacing()
        {
            Prepare("COVERT", 598f);
            Apply(0f);

            Assert.AreEqual(MaximumSize, _text.fontSize, 0.001f);
            Assert.AreEqual(FromSpacing, _text.characterSpacing, 0.001f);
        }

        [Test]
        public void Refit_LandscapeWidth_KeepsOriginalValues()
        {
            Prepare("INDUSTRIAL GRADE", 1824f);
            Apply(0f);

            Assert.AreEqual(MaximumSize, _text.fontSize, 0.001f);
            Assert.AreEqual(FromSpacing, _text.characterSpacing, 0.001f);

            Apply(1f);

            Assert.AreEqual(MaximumSize, _text.fontSize, 0.001f);
            Assert.AreEqual(ToSpacing, _text.characterSpacing, 0.001f);
        }

        [Test]
        public void Refit_WidthChangedMidTween_KeepsProgress()
        {
            Prepare("INDUSTRIAL GRADE", 1824f);
            Apply(0.5f);

            _text.rectTransform.sizeDelta = new Vector2(598f, 80f);
            _tracking.Refit();

            var startSpacing = (float)typeof(TextTrackingIn)
                .GetField("_startSpacing", BindingFlags.Instance | BindingFlags.NonPublic)
                .GetValue(_tracking);

            Assert.Less(_text.fontSize, MaximumSize);
            Assert.AreEqual(Mathf.Lerp(startSpacing, ToSpacing, 0.5f), _text.characterSpacing, 0.001f);
            Assert.AreEqual(0.5f, _text.alpha, 0.001f);
        }

        private void Prepare(string title, float width)
        {
            _text.text = title;
            _text.rectTransform.sizeDelta = new Vector2(width, 80f);
            _tracking.Refit();
        }

        private void Apply(float progress)
        {
            typeof(TextTrackingIn)
                .GetMethod("Apply", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(_tracking, new object[] { progress });
        }
    }
}
