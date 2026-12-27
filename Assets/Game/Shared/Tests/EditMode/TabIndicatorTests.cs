using NUnit.Framework;
using Shared.UI.Effects;
using Shared.UI.Layout.Orientation;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Shared.Tests.EditMode
{
    public class TabIndicatorTests
    {
        private const float TabWidth = 120f;
        private const float LandscapePadding = -32f;

        private static readonly Color LandscapeColor = Color.white;
        private static readonly Color PortraitColor = Color.red;
        private static readonly Color InactiveColor = Color.gray;

        private GameObject _root;
        private RectTransform _indicatorRect;
        private Image[] _graphics;
        private TabIndicator _indicator;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Root", typeof(RectTransform), typeof(Canvas));
            _indicatorRect = CreateRect("Indicator", 0f, 10f);
            _indicator = _indicatorRect.gameObject.AddComponent<TabIndicator>();
            _graphics = new[] { CreateTab("First", 0f), CreateTab("Second", TabWidth) };

            Configure();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_root);
        }

        [Test]
        public void RefreshLayout_Portrait_RecoloursSelectedTabAndSpansIt()
        {
            _indicator.SelectImmediately(0);

            _indicator.RefreshLayout(LayoutOrientation.Portrait, true);

            Assert.AreEqual(PortraitColor, _graphics[0].color);
            Assert.AreEqual(InactiveColor, _graphics[1].color);
            Assert.AreEqual(TabWidth, _indicatorRect.rect.width, 0.01f);
        }

        [Test]
        public void SelectImmediately_AfterPortraitRefresh_UsesPortraitColour()
        {
            _indicator.SelectImmediately(0);
            _indicator.RefreshLayout(LayoutOrientation.Portrait, true);

            _indicator.SelectImmediately(1);

            Assert.AreEqual(InactiveColor, _graphics[0].color);
            Assert.AreEqual(PortraitColor, _graphics[1].color);
        }

        [Test]
        public void RefreshLayout_LandscapeAfterPortrait_RestoresColourAndPadding()
        {
            _indicator.SelectImmediately(0);
            _indicator.RefreshLayout(LayoutOrientation.Portrait, true);

            _indicator.RefreshLayout(LayoutOrientation.Landscape, true);

            Assert.AreEqual(LandscapeColor, _graphics[0].color);
            Assert.AreEqual(TabWidth + LandscapePadding, _indicatorRect.rect.width, 0.01f);
        }

        private RectTransform CreateRect(string name, float position, float width)
        {
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.SetParent(_root.transform, false);
            rect.anchoredPosition = new Vector2(position, 0f);
            rect.sizeDelta = new Vector2(width, 100f);

            return rect;
        }

        private Image CreateTab(string name, float position)
        {
            return CreateRect(name, position, TabWidth).gameObject.AddComponent<Image>();
        }

        private void Configure()
        {
            var serializedIndicator = new SerializedObject(_indicator);
            serializedIndicator.FindProperty("_indicator").objectReferenceValue = _indicatorRect;
            serializedIndicator.FindProperty("_widthPadding").floatValue = LandscapePadding;
            serializedIndicator.FindProperty("_portraitWidthPadding").floatValue = 0f;
            serializedIndicator.FindProperty("_activeColor").colorValue = LandscapeColor;
            serializedIndicator.FindProperty("_portraitActiveColor").colorValue = PortraitColor;
            serializedIndicator.FindProperty("_inactiveColor").colorValue = InactiveColor;

            var tabs = serializedIndicator.FindProperty("_tabs");
            tabs.arraySize = _graphics.Length;

            for (var index = 0; index < _graphics.Length; index++)
            {
                var tab = tabs.GetArrayElementAtIndex(index);
                tab.FindPropertyRelative("_rect").objectReferenceValue = _graphics[index].rectTransform;

                var graphics = tab.FindPropertyRelative("_graphics");
                graphics.arraySize = 1;
                graphics.GetArrayElementAtIndex(0).objectReferenceValue = _graphics[index];
            }

            serializedIndicator.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
