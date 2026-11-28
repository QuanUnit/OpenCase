using Cysharp.Threading.Tasks;
using Features.Saves.Data;

namespace Features.Saves.Services
{
    public interface ISaveService
    {
        UniTask<GameSaveData> Load();

        void Apply(GameSaveData data);

        UniTask Save();

        UniTask Delete();
    }
}
