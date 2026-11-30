using System.Collections.Generic;
using Features.Skins.Configs;
using Shared.Editor.SpriteAtlases;
using Shared.Tools.AssetsExtensions;
using UnityEditor;
using UnityEngine.U2D;

namespace Features.RemoteConfigs.Editor.Icons
{
    public class SkinIconsRelinker : ISpriteReferencesRelinker
    {
        public int Relink(IReadOnlyList<SpriteAtlas> atlases)
        {
            var relinkedCount = 0;

            foreach (var config in AssetDatabaseTools.FindAllAssets<SkinConfig>())
            {
                if (AtlasedSpriteReferences.TryRelink(config.ContextData.SpriteSource, atlases, config.name, out var relinked) == false)
                {
                    continue;
                }

                config.ContextData = new SkinConfig.UIContextData
                {
                    SpriteSource = relinked,
                };

                EditorUtility.SetDirty(config);
                relinkedCount++;
            }

            return relinkedCount;
        }
    }
}
