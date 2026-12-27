using System.Linq;
using Features.Inventory.UI.Panels;
using NUnit.Framework;
using Shared.UI.Layout.Orientation;
using Shared.UI.SelectableSet;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Inventory.Tests.EditMode
{
    public class InventorySubPanelTests
    {
        private const string PrefabPath = "Assets/Game/Features/Inventory/Content/Prefabs/InventorySubPanel.prefab";

        private const float LandscapeButtonHeight = 64f;
        private const float HeightTolerance = 0.5f;

        private GameObject _instance;
        private InventorySubPanel _panel;
        private SelectableSetControlBlock _controls;

        [SetUp]
        public void SetUp()
        {
            _instance = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath));
            _panel = _instance.GetComponent<InventorySubPanel>();
            _controls = _instance.GetComponentInChildren<SelectableSetControlBlock>(true);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_instance);
        }

        [TestCase(false, true, false)]
        [TestCase(true, false, true)]
        public void SetAllSelected_Portrait_ShowsOneOfTwoButtons(bool isAllSelected, bool isSelectAllShown, bool isDeselectAllShown)
        {
            _panel.RefreshLayout(LayoutOrientation.Portrait, true);
            _panel.SetSelectingMode(true);

            _panel.SetAllSelected(isAllSelected);

            Assert.AreEqual(isSelectAllShown, _controls.SelectAllButton.gameObject.activeSelf);
            Assert.AreEqual(isDeselectAllShown, _controls.DeselectAllButton.gameObject.activeSelf);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void SetAllSelected_Landscape_ShowsBothButtons(bool isAllSelected)
        {
            _panel.RefreshLayout(LayoutOrientation.Landscape, false);
            _panel.SetSelectingMode(true);

            _panel.SetAllSelected(isAllSelected);

            Assert.IsTrue(_controls.SelectAllButton.gameObject.activeSelf);
            Assert.IsTrue(_controls.DeselectAllButton.gameObject.activeSelf);
        }

        [Test]
        public void RefreshLayout_BackToLandscapeWhileSelecting_ShowsBothButtons()
        {
            _panel.RefreshLayout(LayoutOrientation.Portrait, true);
            _panel.SetSelectingMode(true);
            _panel.SetAllSelected(true);

            _panel.RefreshLayout(LayoutOrientation.Landscape, true);

            Assert.IsTrue(_controls.SelectAllButton.gameObject.activeSelf);
            Assert.IsTrue(_controls.DeselectAllButton.gameObject.activeSelf);
        }

        [Test]
        public void RefreshLayout_LandscapeAfterPortraitSelecting_KeepsLandscapeButtonHeights()
        {
            var buttons = new[]
            {
                _controls.StartSelectingButton,
                _controls.StopSelectingButton,
                _controls.SelectAllButton,
                _controls.DeselectAllButton,
                _instance.GetComponentsInChildren<Button>(true).Single(button => button.name == "SellButton" && button.transform.parent == _controls.transform),
            };

            LayOut(LayoutOrientation.Portrait, false);
            LayOut(LayoutOrientation.Portrait, true);

            LayOut(LayoutOrientation.Landscape, false);

            foreach (var button in buttons)
            {
                var rect = (RectTransform)button.transform;
                var visual = (RectTransform)rect.Find("Visual");

                Assert.AreEqual(LandscapeButtonHeight, rect.rect.height, HeightTolerance, button.name);
                Assert.AreEqual(LandscapeButtonHeight, visual.rect.height, HeightTolerance, button.name);
            }
        }

        [TestCase(false, false)]
        [TestCase(true, true)]
        public void SetSelectingMode_Portrait_ShowsSelectionControlsOnlyWhileSelecting(bool isSelecting, bool isShown)
        {
            _panel.RefreshLayout(LayoutOrientation.Portrait, true);

            _panel.SetSelectingMode(isSelecting);

            Assert.AreEqual(isShown, _controls.gameObject.activeSelf);
        }

        [Test]
        public void SetSelectingMode_Landscape_KeepsSelectionControlsShown()
        {
            _panel.RefreshLayout(LayoutOrientation.Landscape, false);

            _panel.SetSelectingMode(false);

            Assert.IsTrue(_controls.gameObject.activeSelf);
        }

        private void LayOut(LayoutOrientation orientation, bool isAllSelected)
        {
            foreach (var adapter in _instance.GetComponentsInChildren<OrientationAdapter>(true))
            {
                adapter.Apply(orientation);
            }

            _panel.RefreshLayout(orientation, true);
            _panel.SetSelectingMode(true);
            _panel.SetAllSelected(isAllSelected);

            foreach (var group in _instance.GetComponentsInChildren<LayoutGroup>())
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)group.transform);
            }
        }
    }
}
