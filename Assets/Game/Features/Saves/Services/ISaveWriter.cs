using System;
using Features.Saves.Data;

namespace Features.Saves.Services
{
    public interface ISaveWriter
    {
        public event Action<SaveUrgency> Changed;

        public void Write(GameSaveData data);
    }
}
