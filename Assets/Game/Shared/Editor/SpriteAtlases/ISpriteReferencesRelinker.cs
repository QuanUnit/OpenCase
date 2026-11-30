using System.Collections.Generic;
using UnityEngine.U2D;

namespace Shared.Editor.SpriteAtlases
{
    public interface ISpriteReferencesRelinker
    {
        public int Relink(IReadOnlyList<SpriteAtlas> atlases);
    }
}
