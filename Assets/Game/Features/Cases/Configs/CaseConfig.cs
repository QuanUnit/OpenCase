using System;
using QCore.Tools.Collections;
using Features.Cases.Data;
using Features.Skins.Configs;
using Shared.Identifiers;
using UnityEngine.AddressableAssets;
using UnityEngine;

namespace Features.Cases.Configs
{
    [CreateAssetMenu(menuName = "Configs/Cases/" + nameof(CaseConfig), fileName = nameof(CaseConfig))]
    public class CaseConfig : ScriptableObject
    {
        [EntityIdDefinition] public CaseId Id = new CaseId();
        public string Name;
        public float Price;
        public WeightedMap<SkinConfig> SkinsMapEntries;
        public UIContextData ContextData;
        
        [Serializable]
        public struct UIContextData
        {
            public AssetReferenceAtlasedSprite SpriteSource;
            public Color AccentColor;
        }
    }
}