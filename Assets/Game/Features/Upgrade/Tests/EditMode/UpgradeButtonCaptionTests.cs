using Features.Upgrade.UI.Panels;
using NUnit.Framework;
using Shared.UI.Layout.Orientation;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace Features.Upgrade.Tests.EditMode
{
    public class UpgradeButtonCaptionTests
    {
        private GameObject _root;
        private TMP_Text _label;
        private UpgradeButtonCaption _caption;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Caption", typeof(RectTransform));
            _label = _root.AddComponent<TextMeshProUGUI>();
            _caption = _root.AddComponent<UpgradeButtonCaption>();

            var serializedObject = new SerializedObject(_caption);
            serializedObject.FindProperty("_label").objectReferenceValue = _label;
            serializedObject.FindProperty("_text").stringValue = "UPGRADE";
            serializedObject.FindProperty("_chanceSuffixFormat").stringValue = " · {0}";
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_root);
        }

        [Test]
        public void SetChance_Portrait_AppendsChance()
        {
            _caption.RefreshLayout(LayoutOrientation.Portrait, true);

            _caption.SetChance("61.0%");

            Assert.AreEqual("UPGRADE · 61.0%", _label.text);
        }

        [Test]
        public void SetChance_Landscape_ShowsTextOnly()
        {
            _caption.RefreshLayout(LayoutOrientation.Landscape, false);

            _caption.SetChance("61.0%");

            Assert.AreEqual("UPGRADE", _label.text);
        }

        [Test]
        public void SetEmpty_Portrait_ShowsTextOnly()
        {
            _caption.RefreshLayout(LayoutOrientation.Portrait, true);
            _caption.SetChance("61.0%");

            _caption.SetEmpty();

            Assert.AreEqual("UPGRADE", _label.text);
        }

        [Test]
        public void RefreshLayout_RotationThereAndBack_FollowsOrientation()
        {
            _caption.SetChance("61.0%");

            _caption.RefreshLayout(LayoutOrientation.Portrait, true);
            Assert.AreEqual("UPGRADE · 61.0%", _label.text);

            _caption.RefreshLayout(LayoutOrientation.Landscape, true);
            Assert.AreEqual("UPGRADE", _label.text);
        }
    }
}
