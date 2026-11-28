using Features.Saves.Data;

namespace Features.Saves.Services
{
    public interface ISaveReader
    {
        public void Read(GameSaveData data);
    }
}
