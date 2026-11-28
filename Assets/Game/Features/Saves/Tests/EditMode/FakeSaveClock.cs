using Features.Saves.Services;

namespace Features.Saves.Tests.EditMode
{
    public class FakeSaveClock : ISaveClock
    {
        public float Now { get; set; }
    }
}
