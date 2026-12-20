using System.Collections.Generic;
using System.Linq;
using Features.Skins.Configs;
using Features.Skins.Data;
using Features.Skins.Services;
using Shared.Economy;

namespace Features.Showcase.Tests.EditMode
{
    public class FakeSkinsDatabaseService : ISkinsDatabaseService
    {
        public IEnumerable<SkinConfig> AllSkinsConfigs => Enumerable.Empty<SkinConfig>();

        private readonly Dictionary<SkinId, Wear> _wears = new Dictionary<SkinId, Wear>();
        private readonly Dictionary<SkinId, Rarity> _rarities = new Dictionary<SkinId, Rarity>();

        public void SetWear(SkinId id, Wear wear)
        {
            _wears[id] = wear;
        }

        public void SetRarity(SkinId id, Rarity rarity)
        {
            _rarities[id] = rarity;
        }

        public SkinConfig GetSkinConfigById(SkinId id)
        {
            return null;
        }

        public bool TryGetSkinConfig(SkinId id, out SkinConfig config)
        {
            config = null;

            return false;
        }

        public Wear GetSkinWear(Skin skin)
        {
            return _wears.TryGetValue(skin.ConfigId, out var wear) == true ? wear : Wear.FieldTested;
        }

        public Rarity GetSkinRarity(Skin skin)
        {
            return _rarities.TryGetValue(skin.ConfigId, out var rarity) == true ? rarity : Rarity.MilSpec;
        }

        public IReadOnlyList<SkinConfig> GetByPriceOverlap(Money min, Money max)
        {
            return new List<SkinConfig>();
        }

        public IReadOnlyList<SkinConfig> GetByCollectionAndRarity(SkinCollectionId collection, Rarity rarity)
        {
            return new List<SkinConfig>();
        }
    }
}
