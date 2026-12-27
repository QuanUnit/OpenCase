using NUnit.Framework;
using Shared.UI.Layout;
using Shared.UI.Layout.Orientation;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Shared.Tests.EditMode
{
    public class OrientationAdaptersTests
    {
        private GameObject _root;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Root", typeof(RectTransform), typeof(Canvas));
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_root);
        }

        [Test]
        public void Rect_ApplyPortraitThenLandscape_RestoresValues()
        {
            var target = CreateChild("Target");
            var adapter = target.gameObject.AddComponent<OrientationRect>();
            SetRect(target, new Vector2(0.1f, 0.2f), new Vector2(0.3f, 0.4f), new Vector2(0.5f, 0f), new Vector2(13.3f, -7.7f), new Vector2(101.1f, 55.5f));
            adapter.Capture(LayoutOrientation.Landscape);
            SetRect(target, Vector2.zero, Vector2.one, new Vector2(0f, 1f), new Vector2(1f, 2f), new Vector2(3f, 4f));
            adapter.Capture(LayoutOrientation.Portrait);

            adapter.Apply(LayoutOrientation.Landscape);
            adapter.Apply(LayoutOrientation.Portrait);

            AssertRect(target, Vector2.zero, Vector2.one, new Vector2(0f, 1f), new Vector2(1f, 2f), new Vector2(3f, 4f));

            adapter.Apply(LayoutOrientation.Landscape);

            AssertRect(target, new Vector2(0.1f, 0.2f), new Vector2(0.3f, 0.4f), new Vector2(0.5f, 0f), new Vector2(13.3f, -7.7f), new Vector2(101.1f, 55.5f));
        }

        [Test]
        public void Rect_ApplyOnInactiveObject_AppliesProfile()
        {
            var target = CreateChild("Target");
            var adapter = target.gameObject.AddComponent<OrientationRect>();
            target.sizeDelta = new Vector2(10f, 20f);
            adapter.Capture(LayoutOrientation.Portrait);
            target.sizeDelta = new Vector2(100f, 100f);
            target.gameObject.SetActive(false);

            adapter.Apply(LayoutOrientation.Portrait);

            Assert.AreEqual(new Vector2(10f, 20f), target.sizeDelta);
        }

        [Test]
        public void LayoutElement_ApplyPortraitThenLandscape_RestoresValues()
        {
            var target = CreateChild("Target");
            var element = target.gameObject.AddComponent<LayoutElement>();
            var adapter = target.gameObject.AddComponent<OrientationLayoutElement>();
            SetElement(element, 1f, 2f, 3f, 4f, 5f, 6f, false);
            adapter.Capture(LayoutOrientation.Landscape);
            SetElement(element, 10f, 20f, 30f, 40f, -1f, -1f, true);
            adapter.Capture(LayoutOrientation.Portrait);

            adapter.Apply(LayoutOrientation.Landscape);
            adapter.Apply(LayoutOrientation.Portrait);

            AssertElement(element, 10f, 20f, 30f, 40f, -1f, -1f, true);

            adapter.Apply(LayoutOrientation.Landscape);

            AssertElement(element, 1f, 2f, 3f, 4f, 5f, 6f, false);
        }

        [Test]
        public void AxisLayout_ApplyPortraitThenLandscape_RestoresValues()
        {
            var target = CreateChild("Target");
            var group = target.gameObject.AddComponent<AxisLayoutGroup>();
            var adapter = target.gameObject.AddComponent<OrientationAxisLayout>();
            group.Axis = RectTransform.Axis.Horizontal;
            group.padding = new RectOffset(1, 2, 3, 4);
            group.spacing = 5f;
            group.childAlignment = TextAnchor.UpperLeft;
            group.childControlWidth = true;
            group.childForceExpandHeight = false;
            adapter.Capture(LayoutOrientation.Landscape);
            group.Axis = RectTransform.Axis.Vertical;
            group.padding = new RectOffset(5, 6, 7, 8);
            group.spacing = 9f;
            group.childAlignment = TextAnchor.LowerRight;
            group.childControlWidth = false;
            group.childForceExpandHeight = true;
            group.reverseArrangement = true;
            adapter.Capture(LayoutOrientation.Portrait);

            adapter.Apply(LayoutOrientation.Landscape);
            adapter.Apply(LayoutOrientation.Portrait);

            Assert.AreEqual(RectTransform.Axis.Vertical, group.Axis);
            Assert.AreEqual(5, group.padding.left);
            Assert.AreEqual(8, group.padding.bottom);
            Assert.AreEqual(9f, group.spacing);
            Assert.AreEqual(TextAnchor.LowerRight, group.childAlignment);
            Assert.AreEqual(false, group.childControlWidth);
            Assert.AreEqual(true, group.childForceExpandHeight);
            Assert.AreEqual(true, group.reverseArrangement);

            adapter.Apply(LayoutOrientation.Landscape);

            Assert.AreEqual(RectTransform.Axis.Horizontal, group.Axis);
            Assert.AreEqual(1, group.padding.left);
            Assert.AreEqual(2, group.padding.right);
            Assert.AreEqual(3, group.padding.top);
            Assert.AreEqual(4, group.padding.bottom);
            Assert.AreEqual(5f, group.spacing);
            Assert.AreEqual(TextAnchor.UpperLeft, group.childAlignment);
            Assert.AreEqual(true, group.childControlWidth);
            Assert.AreEqual(false, group.childForceExpandHeight);
            Assert.AreEqual(false, group.reverseArrangement);
        }

        [Test]
        public void Grid_ApplyPortraitThenLandscape_RestoresValuesAndColumns()
        {
            var target = CreateChild("Target");
            target.sizeDelta = new Vector2(200f, 400f);
            var grid = target.gameObject.AddComponent<GridLayoutGroup>();
            var fitter = target.gameObject.AddComponent<GridColumnsFitter>();
            var pageCapacity = target.gameObject.AddComponent<GridPageCapacity>();
            var adapter = target.gameObject.AddComponent<OrientationGrid>();
            grid.cellSize = new Vector2(100f, 80f);
            grid.spacing = Vector2.zero;
            fitter.Configure(2, 0f);
            pageCapacity.Configure(0f);
            adapter.Capture(LayoutOrientation.Landscape);
            grid.cellSize = new Vector2(100f, 60f);
            fitter.Configure(0, 45f);
            pageCapacity.Configure(45f);
            adapter.Capture(LayoutOrientation.Portrait);

            adapter.Apply(LayoutOrientation.Landscape);
            adapter.Apply(LayoutOrientation.Portrait);

            Assert.AreEqual(4, grid.constraintCount);
            Assert.AreEqual(new Vector2(50f, 60f), grid.cellSize);
            Assert.AreEqual(45f, pageCapacity.MinCellWidth);

            adapter.Apply(LayoutOrientation.Landscape);

            Assert.AreEqual(2, grid.constraintCount);
            Assert.AreEqual(new Vector2(100f, 80f), grid.cellSize);
            Assert.AreEqual(2, fitter.ColumnsCount);
            Assert.AreEqual(0f, pageCapacity.MinCellWidth);
        }

        [Test]
        public void Grid_FitterDisabledInProfile_KeepsProfileCellSize()
        {
            var target = CreateChild("Target");
            target.sizeDelta = new Vector2(200f, 400f);
            var grid = target.gameObject.AddComponent<GridLayoutGroup>();
            var fitter = target.gameObject.AddComponent<GridColumnsFitter>();
            var adapter = target.gameObject.AddComponent<OrientationGrid>();
            grid.cellSize = new Vector2(37f, 41f);
            fitter.enabled = false;
            adapter.Capture(LayoutOrientation.Landscape);
            fitter.enabled = true;
            fitter.Configure(4, 0f);
            adapter.Capture(LayoutOrientation.Portrait);

            adapter.Apply(LayoutOrientation.Portrait);
            adapter.Apply(LayoutOrientation.Landscape);

            Assert.AreEqual(false, fitter.enabled);
            Assert.AreEqual(new Vector2(37f, 41f), grid.cellSize);
        }

        [Test]
        public void Text_ApplyPortraitThenLandscape_RestoresValues()
        {
            var target = CreateChild("Target");
            var text = target.gameObject.AddComponent<TextMeshProUGUI>();
            var adapter = target.gameObject.AddComponent<OrientationText>();
            text.fontSize = 23.5f;
            text.alignment = TextAlignmentOptions.TopLeft;
            adapter.Capture(LayoutOrientation.Landscape);
            text.fontSize = 17f;
            text.alignment = TextAlignmentOptions.Center;
            adapter.Capture(LayoutOrientation.Portrait);

            adapter.Apply(LayoutOrientation.Landscape);
            adapter.Apply(LayoutOrientation.Portrait);

            Assert.AreEqual(17f, text.fontSize);
            Assert.AreEqual(TextAlignmentOptions.Center, text.alignment);

            adapter.Apply(LayoutOrientation.Landscape);

            Assert.AreEqual(23.5f, text.fontSize);
            Assert.AreEqual(TextAlignmentOptions.TopLeft, text.alignment);
        }

        [Test]
        public void Text_AutoSizingInPortraitOnly_SwitchesBothWays()
        {
            var target = CreateChild("Target");
            var text = target.gameObject.AddComponent<TextMeshProUGUI>();
            var adapter = target.gameObject.AddComponent<OrientationText>();
            text.enableAutoSizing = false;
            text.fontSize = 48f;
            adapter.Capture(LayoutOrientation.Landscape);
            text.fontSizeMin = 22f;
            text.fontSizeMax = 37f;
            text.enableAutoSizing = true;
            adapter.Capture(LayoutOrientation.Portrait);

            adapter.Apply(LayoutOrientation.Landscape);
            adapter.Apply(LayoutOrientation.Portrait);

            Assert.AreEqual(true, text.enableAutoSizing);
            Assert.AreEqual(22f, text.fontSizeMin);
            Assert.AreEqual(37f, text.fontSizeMax);

            adapter.Apply(LayoutOrientation.Landscape);

            Assert.AreEqual(false, text.enableAutoSizing);
            Assert.AreEqual(48f, text.fontSize);
        }

        [Test]
        public void Text_NoAutoSizingInProfiles_LeavesAutoSizingUntouched()
        {
            var target = CreateChild("Target");
            var text = target.gameObject.AddComponent<TextMeshProUGUI>();
            var adapter = target.gameObject.AddComponent<OrientationText>();
            adapter.Capture(LayoutOrientation.Landscape);
            adapter.Capture(LayoutOrientation.Portrait);
            text.enableAutoSizing = true;

            adapter.Apply(LayoutOrientation.Portrait);

            Assert.AreEqual(true, text.enableAutoSizing);
        }

        [Test]
        public void Text_WrappingInPortraitOnly_SwitchesBothWays()
        {
            var target = CreateChild("Target");
            var text = target.gameObject.AddComponent<TextMeshProUGUI>();
            var adapter = target.gameObject.AddComponent<OrientationText>();
            text.textWrappingMode = TextWrappingModes.NoWrap;
            adapter.Capture(LayoutOrientation.Landscape);
            text.textWrappingMode = TextWrappingModes.Normal;
            adapter.Capture(LayoutOrientation.Portrait);

            adapter.Apply(LayoutOrientation.Portrait);
            Assert.AreEqual(TextWrappingModes.Normal, text.textWrappingMode);

            adapter.Apply(LayoutOrientation.Landscape);
            Assert.AreEqual(TextWrappingModes.NoWrap, text.textWrappingMode);
        }

        [Test]
        public void Active_ApplyPortraitThenLandscape_SwitchesObjectsAndBehaviours()
        {
            var host = CreateChild("Host");
            var landscapeObject = CreateChild("LandscapeObject").gameObject;
            var portraitObject = CreateChild("PortraitObject").gameObject;
            var landscapeBehaviour = CreateChild("LandscapeBehaviour").gameObject.AddComponent<Image>();
            var portraitBehaviour = CreateChild("PortraitBehaviour").gameObject.AddComponent<Image>();
            var adapter = host.gameObject.AddComponent<OrientationActive>();
            SetReferences(adapter, "_landscapeObjects", landscapeObject);
            SetReferences(adapter, "_portraitObjects", portraitObject);
            SetReferences(adapter, "_landscapeBehaviours", landscapeBehaviour);
            SetReferences(adapter, "_portraitBehaviours", portraitBehaviour);

            adapter.Apply(LayoutOrientation.Portrait);

            Assert.AreEqual(false, landscapeObject.activeSelf);
            Assert.AreEqual(true, portraitObject.activeSelf);
            Assert.AreEqual(false, landscapeBehaviour.enabled);
            Assert.AreEqual(true, portraitBehaviour.enabled);

            adapter.Apply(LayoutOrientation.Landscape);

            Assert.AreEqual(true, landscapeObject.activeSelf);
            Assert.AreEqual(false, portraitObject.activeSelf);
            Assert.AreEqual(true, landscapeBehaviour.enabled);
            Assert.AreEqual(false, portraitBehaviour.enabled);
        }

        [Test]
        public void Overlay_ApplyPortraitThenLandscape_RestoresSortingAndRect()
        {
            var target = CreateChild("Popup");
            target.gameObject.AddComponent<Canvas>();
            var adapter = target.gameObject.AddComponent<OrientationOverlay>();
            var canvas = target.GetComponent<Canvas>();
            SetRect(target, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), new Vector2(3f, 4f), new Vector2(-10f, -20f));
            adapter.Capture(LayoutOrientation.Landscape);

            adapter.Apply(LayoutOrientation.Portrait);

            Assert.AreEqual(true, canvas.overrideSorting);
            Assert.AreEqual(10, canvas.sortingOrder);

            adapter.Apply(LayoutOrientation.Landscape);

            Assert.AreEqual(false, canvas.overrideSorting);
            AssertRect(target, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), new Vector2(3f, 4f), new Vector2(-10f, -20f));
        }

        [Test]
        public void SafeArea_ApplyPortraitThenLandscape_RestoresRect()
        {
            var target = CreateChild("Content");
            var adapter = target.gameObject.AddComponent<SafeAreaFitter>();
            SetRect(target, Vector2.zero, Vector2.one, new Vector2(0.5f, 1f), new Vector2(3f, 4f), new Vector2(-10f, -20f));
            adapter.Capture(LayoutOrientation.Landscape);

            adapter.Apply(LayoutOrientation.Portrait);

            Assert.AreEqual(Vector2.zero, target.offsetMin);
            Assert.AreEqual(Vector2.zero, target.offsetMax);

            adapter.Apply(LayoutOrientation.Landscape);

            AssertRect(target, Vector2.zero, Vector2.one, new Vector2(0.5f, 1f), new Vector2(3f, 4f), new Vector2(-10f, -20f));
        }

        private RectTransform CreateChild(string name)
        {
            var child = new GameObject(name, typeof(RectTransform));
            child.transform.SetParent(_root.transform, false);

            return (RectTransform)child.transform;
        }

        private void SetReferences(Object owner, string propertyName, Object reference)
        {
            var serializedObject = new SerializedObject(owner);
            var property = serializedObject.FindProperty(propertyName);
            property.arraySize = 1;
            property.GetArrayElementAtIndex(0).objectReferenceValue = reference;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        private void SetRect(RectTransform target, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPosition, Vector2 sizeDelta)
        {
            target.anchorMin = anchorMin;
            target.anchorMax = anchorMax;
            target.pivot = pivot;
            target.anchoredPosition = anchoredPosition;
            target.sizeDelta = sizeDelta;
        }

        private void AssertRect(RectTransform target, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPosition, Vector2 sizeDelta)
        {
            Assert.AreEqual(anchorMin, target.anchorMin);
            Assert.AreEqual(anchorMax, target.anchorMax);
            Assert.AreEqual(pivot, target.pivot);
            Assert.AreEqual(anchoredPosition, target.anchoredPosition);
            Assert.AreEqual(sizeDelta, target.sizeDelta);
        }

        private void SetElement(LayoutElement element, float minWidth, float minHeight, float preferredWidth, float preferredHeight, float flexibleWidth, float flexibleHeight, bool isIgnored)
        {
            element.minWidth = minWidth;
            element.minHeight = minHeight;
            element.preferredWidth = preferredWidth;
            element.preferredHeight = preferredHeight;
            element.flexibleWidth = flexibleWidth;
            element.flexibleHeight = flexibleHeight;
            element.ignoreLayout = isIgnored;
        }

        private void AssertElement(LayoutElement element, float minWidth, float minHeight, float preferredWidth, float preferredHeight, float flexibleWidth, float flexibleHeight, bool isIgnored)
        {
            Assert.AreEqual(minWidth, element.minWidth);
            Assert.AreEqual(minHeight, element.minHeight);
            Assert.AreEqual(preferredWidth, element.preferredWidth);
            Assert.AreEqual(preferredHeight, element.preferredHeight);
            Assert.AreEqual(flexibleWidth, element.flexibleWidth);
            Assert.AreEqual(flexibleHeight, element.flexibleHeight);
            Assert.AreEqual(isIgnored, element.ignoreLayout);
        }
    }
}
