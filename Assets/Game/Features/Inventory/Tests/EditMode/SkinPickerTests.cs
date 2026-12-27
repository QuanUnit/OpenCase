using Features.Inventory.UI.Panels;
using NUnit.Framework;
using Shared.UI.Layout.Orientation;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Inventory.Tests.EditMode
{
    public class SkinPickerTests
    {
        private const string PrefabPath = "Assets/Game/Features/Inventory/Content/Prefabs/SkinPicker.prefab";

        private GameObject _instance;

        [SetUp]
        public void SetUp()
        {
            _instance = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath));
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_instance);
        }

        [Test]
        public void RefreshLayout_OrientationChanged_ClosesDropdowns()
        {
            var popups = OpenDropdowns();

            _instance.GetComponent<SkinPicker>().RefreshLayout(LayoutOrientation.Portrait, true);

            Assert.AreEqual(3, popups.Length);

            foreach (var popup in popups)
            {
                Assert.IsFalse(popup.activeSelf);
            }
        }

        [Test]
        public void RefreshLayout_SameOrientation_KeepsDropdownsOpen()
        {
            var popups = OpenDropdowns();

            _instance.GetComponent<SkinPicker>().RefreshLayout(LayoutOrientation.Portrait, false);

            foreach (var popup in popups)
            {
                Assert.IsTrue(popup.activeSelf);
            }
        }

        [Test]
        public void RefreshLayout_SameOrientation_MovesOpenDropdownBackIntoTheCanvas()
        {
            var canvas = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas));

            try
            {
                canvas.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
                var canvasRect = (RectTransform)canvas.transform;
                canvasRect.sizeDelta = new Vector2(1600f, 1200f);
                _instance.transform.SetParent(canvasRect, false);
                LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)_instance.transform);

                var dropdown = _instance.transform.Find("Toolbar/RarityDropdown").GetComponent<SkinPickerDropdown>();
                var options = new SkinPickerDropdownOption.Data[8];

                for (var index = 0; index < options.Length; index++)
                {
                    options[index] = new SkinPickerDropdownOption.Data() { Label = "Option" };
                }

                dropdown.SetOptions(options);
                _instance.transform.position += Vector3.up * (canvasRect.rect.yMin + 100f - dropdown.transform.position.y);

                var serializedDropdown = new SerializedObject(dropdown);
                var popup = (GameObject)serializedDropdown.FindProperty("_popup").objectReferenceValue;
                var list = (RectTransform)popup.transform.Find("Panel");
                popup.SetActive(true);
                LayoutRebuilder.ForceRebuildLayoutImmediate(list);

                Assert.Less(GetBottom(list), canvasRect.rect.yMin);

                _instance.GetComponent<SkinPicker>().RefreshLayout(LayoutOrientation.Portrait, false);

                Assert.GreaterOrEqual(GetBottom(list), canvasRect.rect.yMin);
                Assert.IsTrue(popup.activeSelf);
            }
            finally
            {
                _instance.transform.SetParent(null, false);
                Object.DestroyImmediate(canvas);
            }
        }

        private float GetBottom(RectTransform target)
        {
            var corners = new Vector3[4];
            target.GetWorldCorners(corners);

            return corners[0].y;
        }

        private GameObject[] OpenDropdowns()
        {
            var dropdowns = _instance.GetComponentsInChildren<SkinPickerDropdown>(true);
            var popups = new GameObject[dropdowns.Length];

            for (var index = 0; index < dropdowns.Length; index++)
            {
                var serializedDropdown = new SerializedObject(dropdowns[index]);
                popups[index] = (GameObject)serializedDropdown.FindProperty("_popup").objectReferenceValue;
                popups[index].SetActive(true);
            }

            return popups;
        }
    }
}
