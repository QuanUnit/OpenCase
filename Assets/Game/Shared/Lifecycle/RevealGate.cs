using System;

namespace Shared.Lifecycle
{
    public class RevealGate : IRevealGate
    {
        public event Action Opened;

        private int _holdsCount;

        public bool IsOpen => _holdsCount == 0;

        public IDisposable Hold()
        {
            _holdsCount++;

            return new RevealHold(this);
        }

        private void Release()
        {
            _holdsCount--;

            if (_holdsCount == 0)
            {
                Opened?.Invoke();
            }
        }

        private class RevealHold : IDisposable
        {
            private readonly RevealGate _gate;

            private bool _isReleased;

            public RevealHold(RevealGate gate)
            {
                _gate = gate;
            }

            public void Dispose()
            {
                if (_isReleased == true)
                {
                    return;
                }

                _isReleased = true;
                _gate.Release();
            }
        }
    }
}
