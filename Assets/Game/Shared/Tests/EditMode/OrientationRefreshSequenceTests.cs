using System.Collections.Generic;
using NUnit.Framework;
using Shared.UI.Layout.Orientation;
using UnityEngine;

namespace Shared.Tests.EditMode
{
    public class OrientationRefreshSequenceTests
    {
        private readonly List<string> _calls = new List<string>();

        private GameObject _target;

        [SetUp]
        public void SetUp()
        {
            _calls.Clear();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_target);
        }

        [Test]
        public void Run_SafeAreaAfterLayout_FitsSafeAreaBeforeRebuildAndOthers()
        {
            var refreshables = new IOrientationRefreshable[]
            {
                new RecordingRefreshable("panel", _calls),
                new RecordingSafeAreaRefreshable("safeArea", _calls),
                new RecordingRefreshable("child", _calls)
            };

            OrientationRefreshSequence.Run(refreshables, LayoutOrientation.Portrait, false, () => _calls.Add("rebuild"));

            CollectionAssert.AreEqual(new[] { "safeArea", "rebuild", "panel", "child" }, _calls);
        }

        [Test]
        public void Run_DisabledComponent_IsSkipped()
        {
            _target = new GameObject("Fitter", typeof(RectTransform));
            var fitter = _target.AddComponent<SafeAreaFitter>();
            var rect = (RectTransform)_target.transform;
            rect.anchorMin = new Vector2(0.25f, 0.25f);
            fitter.enabled = false;

            OrientationRefreshSequence.Run(new IOrientationRefreshable[] { fitter }, LayoutOrientation.Landscape, false, () => { });

            Assert.AreEqual(new Vector2(0.25f, 0.25f), rect.anchorMin);

            fitter.enabled = true;
            rect.anchorMin = new Vector2(0.25f, 0.25f);
            OrientationRefreshSequence.Run(new IOrientationRefreshable[] { fitter }, LayoutOrientation.Landscape, false, () => { });

            Assert.AreNotEqual(new Vector2(0.25f, 0.25f), rect.anchorMin);
        }

        private class RecordingRefreshable : IOrientationRefreshable
        {
            private readonly string _name;
            private readonly List<string> _calls;

            public RecordingRefreshable(string name, List<string> calls)
            {
                _name = name;
                _calls = calls;
            }

            public void RefreshLayout(LayoutOrientation orientation, bool isOrientationChanged)
            {
                _calls.Add(_name);
            }
        }

        private class RecordingSafeAreaRefreshable : RecordingRefreshable, ISafeAreaRefreshable
        {
            public RecordingSafeAreaRefreshable(string name, List<string> calls) : base(name, calls)
            {
            }
        }
    }
}
