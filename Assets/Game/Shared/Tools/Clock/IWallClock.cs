using System;

namespace Shared.Tools.Clock
{
    public interface IWallClock
    {
        public DateTime UtcNow { get; }
    }
}
