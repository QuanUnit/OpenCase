using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Shared.Editor.SpriteAtlases
{
    [Serializable]
    public class SpriteAtlasRule
    {
        public string SourceFolderPath => AssetDatabase.GetAssetPath(_sourceFolder);
        public string OutputFolderPath => AssetDatabase.GetAssetPath(_outputFolder);
        public bool AtlasPerSubfolder => _atlasPerSubfolder;
        public string AtlasName => _atlasName;
        public bool RegisterInAddressables => _registerInAddressables;
        public string AddressablesGroupName => _addressablesGroupName;
        public bool UncompressedSprites => _uncompressedSprites;
        public bool KeepSmallerSpriteOverrides => _keepSmallerSpriteOverrides;
        public int Padding => _padding;
        public IReadOnlyList<SpriteAtlasPlatformSettings> Platforms => _platforms;

        public string[] GetExcludedFolderPaths()
        {
            return _excludedFolders.Select(AssetDatabase.GetAssetPath).ToArray();
        }

        [SerializeField] private DefaultAsset _sourceFolder;
        [SerializeField] private DefaultAsset _outputFolder;
        [SerializeField] private List<DefaultAsset> _excludedFolders = new List<DefaultAsset>();
        [SerializeField] private bool _atlasPerSubfolder;
        [SerializeField] private string _atlasName;
        [SerializeField] private bool _registerInAddressables = true;
        [SerializeField] private string _addressablesGroupName;
        [SerializeField] private bool _uncompressedSprites;
        [SerializeField] private bool _keepSmallerSpriteOverrides;
        [SerializeField, Min(0)] private int _padding = 4;
        [SerializeField] private List<SpriteAtlasPlatformSettings> _platforms = new List<SpriteAtlasPlatformSettings>();
    }
}
