using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace Features.Saves.Storage
{
    public interface ISaveStorage
    {
        UniTask<IReadOnlyList<string>> Load();

        UniTask Save(string json);

        UniTask Delete();
    }
}
