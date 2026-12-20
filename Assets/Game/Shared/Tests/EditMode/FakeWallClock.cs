using System;
using Shared.Tools.Clock;

namespace Shared.Tests.EditMode
{
    public class FakeWallClock : IWallClock
    {
        public DateTime UtcNow { get; set; }

        public void Advance(TimeSpan duration)
        {
            UtcNow += duration;
        }
    }
}
