using UnityEngine;

namespace Features.Saves.Services
{
    public class RealtimeSaveClock : ISaveClock
    {
        public float Now => Time.realtimeSinceStartup;
    }
}
