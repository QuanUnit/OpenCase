using NUnit.Framework;
using Shared.UI.Layout.Orientation;
using UnityEngine;

namespace Shared.Tests.EditMode
{
    public class ScreenStateTrackerTests
    {
        private ScreenStateTracker _tracker;

        [SetUp]
        public void SetUp()
        {
            _tracker = new ScreenStateTracker();
        }

        [Test]
        public void Track_FirstCall_ReportsSize()
        {
            var change = _tracker.Track(1080, 1920, new Rect(0f, 0f, 1080f, 1920f));

            Assert.AreEqual(ScreenChange.Size, change);
        }

        [TestCase(0, 0)]
        [TestCase(0, 1920)]
        [TestCase(1080, 0)]
        public void Track_ZeroSize_ReportsNothingAndKeepsState(int width, int height)
        {
            _tracker.Track(1080, 1920, new Rect(0f, 0f, 1080f, 1920f));

            var zero = _tracker.Track(width, height, new Rect());
            var back = _tracker.Track(1080, 1920, new Rect(0f, 0f, 1080f, 1920f));

            Assert.AreEqual(ScreenChange.None, zero);
            Assert.AreEqual(ScreenChange.None, back);
        }

        [Test]
        public void Track_SameState_ReportsNothing()
        {
            _tracker.Track(1080, 1920, new Rect(0f, 0f, 1080f, 1920f));

            var change = _tracker.Track(1080, 1920, new Rect(0f, 0f, 1080f, 1920f));

            Assert.AreEqual(ScreenChange.None, change);
        }

        [Test]
        public void Track_OnlySafeAreaChanged_ReportsSafeArea()
        {
            _tracker.Track(1080, 1920, new Rect(0f, 0f, 1080f, 1920f));

            var change = _tracker.Track(1080, 1920, new Rect(0f, 60f, 1080f, 1760f));

            Assert.AreEqual(ScreenChange.SafeArea, change);
        }

        [Test]
        public void Track_SizeAndSafeAreaChanged_ReportsSize()
        {
            _tracker.Track(1080, 1920, new Rect(0f, 0f, 1080f, 1920f));

            var change = _tracker.Track(1920, 1080, new Rect(60f, 0f, 1800f, 1080f));

            Assert.AreEqual(ScreenChange.Size, change);
        }

        [Test]
        public void Track_LateSafeAreaAfterSize_ReportsSafeAreaOnce()
        {
            _tracker.Track(1920, 1080, new Rect(0f, 0f, 1920f, 1080f));
            _tracker.Track(1080, 1920, new Rect(0f, 0f, 1920f, 1080f));

            var late = _tracker.Track(1080, 1920, new Rect(0f, 60f, 1080f, 1760f));
            var next = _tracker.Track(1080, 1920, new Rect(0f, 60f, 1080f, 1760f));

            Assert.AreEqual(ScreenChange.SafeArea, late);
            Assert.AreEqual(ScreenChange.None, next);
        }
    }
}
