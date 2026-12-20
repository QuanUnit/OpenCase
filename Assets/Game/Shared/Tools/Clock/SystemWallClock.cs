using System;

namespace Shared.Tools.Clock
{
    public class SystemWallClock : IWallClock
    {
        public DateTime UtcNow => DateTime.UtcNow;
    }
}
