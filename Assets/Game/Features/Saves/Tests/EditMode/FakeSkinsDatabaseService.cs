using System;
using System.Collections.Generic;
using Features.Skins.Configs;
using Features.Skins.Data;
using Features.Skins.Services;
using Shared.Economy;

namespace Features.Saves.Tests.EditMode
{
    public class FakeSkinsDatabaseService : ISkinsDatabaseService
    {
        private readonly Dictionary<string, SkinConfig> _configs = new Dictionary<string, SkinConfig>();

        public IEnumerable<SkinConfig> AllSkinsConfigs => _configs.Values;

        public void Register(SkinConfig config)
        {
            _configs.Add(config.Id.Value, config);
        }

        public SkinConfig GetSkinConfigById(SkinId id)
        {
            return _configs[id.Value];
        }

        public bool TryGetSkinConfig(SkinId id, out SkinConfig config)
        {
            return _configs.TryGetValue(id.Value, out config);
        }

        public Wear GetSkinWear(Skin skin)
        {
            throw new NotSupportedException();
        }

        public Rarity GetSkinRarity(Skin skin)
        {
            throw new NotSupportedException();
        }

        public SkinConfig GetRandomSkinConfig()
        {
            throw new NotSupportedException();
        }

        public IReadOnlyList<SkinConfig> GetByPriceOverlap(Money min, Money max)
        {
            throw new NotSupportedException();
        }

        public IReadOnlyList<SkinConfig> GetByCollectionAndRarity(SkinCollectionId collection, Rarity rarity)
        {
            throw new NotSupportedException();
        }
    }
}
