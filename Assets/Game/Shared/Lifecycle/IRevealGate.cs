using System;

namespace Shared.Lifecycle
{
    public interface IRevealGate
    {
        public event Action Opened;

        public bool IsOpen { get; }

        public IDisposable Hold();
    }
}
