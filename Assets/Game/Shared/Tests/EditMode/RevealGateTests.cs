using NUnit.Framework;
using Shared.Lifecycle;

namespace Shared.Tests.EditMode
{
    public class RevealGateTests
    {
        private RevealGate _gate;

        [SetUp]
        public void SetUp()
        {
            _gate = new RevealGate();
        }

        [Test]
        public void Hold_ThenDispose_Opens()
        {
            Assert.IsTrue(_gate.IsOpen == true);

            var hold = _gate.Hold();

            Assert.IsTrue(_gate.IsOpen == false);

            hold.Dispose();

            Assert.IsTrue(_gate.IsOpen == true);
        }

        [Test]
        public void TwoHolds_OpenOnlyAfterBothDisposed()
        {
            var first = _gate.Hold();
            var second = _gate.Hold();

            first.Dispose();

            Assert.IsTrue(_gate.IsOpen == false);

            second.Dispose();

            Assert.IsTrue(_gate.IsOpen == true);
        }

        [Test]
        public void Dispose_LastHold_RaisesOpenedOnce()
        {
            var openedCount = 0;
            _gate.Opened += () => openedCount++;
            var first = _gate.Hold();
            var second = _gate.Hold();

            first.Dispose();
            Assert.AreEqual(0, openedCount);

            second.Dispose();
            second.Dispose();
            Assert.AreEqual(1, openedCount);
        }

        [Test]
        public void Dispose_Twice_CountsOnce()
        {
            var first = _gate.Hold();
            _gate.Hold();

            first.Dispose();
            first.Dispose();

            Assert.IsTrue(_gate.IsOpen == false);
        }
    }
}
