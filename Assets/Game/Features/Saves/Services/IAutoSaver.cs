using Cysharp.Threading.Tasks;

namespace Features.Saves.Services
{
    public interface IAutoSaver
    {
        void Enable();

        UniTask Disable();
    }
}
