using NUnit.Framework;
using Shared.UI.Layout;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Shared.Tests.EditMode
{
    public class ContentHeightFitterTests
    {
        private GameObject _parent;
        private RectTransform _window;
        private LayoutElement _content;
        private ContentHeightFitter _fitter;

        [SetUp]
        public void SetUp()
        {
            _parent = new GameObject("Parent", typeof(RectTransform));
            ((RectTransform)_parent.transform).sizeDelta = new Vector2(700f, 1000f);

            _window = CreateChild("Window", _parent.transform);
            _window.sizeDelta = new Vector2(600f, 300f);

            var content = CreateChild("Content", _window);
            _content = content.gameObject.AddComponent<LayoutElement>();

            _fitter = _window.gameObject.AddComponent<ContentHeightFitter>();

            var serialized = new SerializedObject(_fitter);
            serialized.FindProperty("_content").objectReferenceValue = content;
            serialized.FindProperty("_chromeHeight").floatValue = 100f;
            serialized.FindProperty("_margin").floatValue = 40f;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_parent);
        }

        [Test]
        public void Refresh_ContentFits_HugsContent()
        {
            _content.preferredHeight = 500f;

            _fitter.Refresh();

            Assert.AreEqual(600f, _window.rect.height, 0.01f);
        }

        [Test]
        public void Refresh_ContentTooTall_StopsAtParentMinusMargin()
        {
            _content.preferredHeight = 2000f;

            _fitter.Refresh();

            Assert.AreEqual(960f, _window.rect.height, 0.01f);
        }

        [Test]
        public void Refresh_Always_KeepsWidth()
        {
            _content.preferredHeight = 500f;

            _fitter.Refresh();

            Assert.AreEqual(600f, _window.rect.width, 0.01f);
        }

        [Test]
        public void Refresh_GridNeverLaidOut_HugsItsRows()
        {
            Object.DestroyImmediate(_content);
            var content = (RectTransform)_window.Find("Content");
            var grid = content.gameObject.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(100f, 100f);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 2;

            for (var index = 0; index < 4; index++)
            {
                CreateChild("Cell", content);
            }

            _fitter.Refresh();

            Assert.AreEqual(300f, _window.rect.height, 0.01f);
        }

        private RectTransform CreateChild(string name, Transform parent)
        {
            var child = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            child.SetParent(parent, false);

            return child;
        }
    }
}
