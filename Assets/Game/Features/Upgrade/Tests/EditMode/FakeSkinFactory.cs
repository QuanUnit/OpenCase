using System.Collections.Generic;
using Features.Skins.Configs;
using Features.Skins.Data;
using Features.Skins.Services;
using Shared.Identifiers;

namespace Features.Upgrade.Tests.EditMode
{
    public class FakeSkinFactory : ISkinFactory
    {
        public int CreatedCount { get; private set; }

        private readonly Dictionary<SkinConfig, Queue<float>> _prices = new Dictionary<SkinConfig, Queue<float>>();
        private readonly Dictionary<SkinConfig, float> _lastPrices = new Dictionary<SkinConfig, float>();

        public void SetPrices(SkinConfig config, params float[] prices)
        {
            _prices[config] = new Queue<float>(prices);
        }

        public Skin CreateRandom(SkinConfig config)
        {
            CreatedCount++;

            var queue = _prices[config];

            if (queue.Count > 0)
            {
                _lastPrices[config] = queue.Dequeue();
            }

            return new Skin(config.Id, EntityIds.CreateUnique<SkinInstanceId>(SkinInstanceId.EntityName), 0.1f, _lastPrices[config], false, false);
        }

        public Skin Create(SkinConfig config, float floatValue, bool isStatTrak)
        {
            return new Skin(config.Id, EntityIds.CreateUnique<SkinInstanceId>(SkinInstanceId.EntityName), floatValue, 0f, isStatTrak, false);
        }

        public Skin Restore(SkinConfig config, SkinInstanceId id, float floatValue, bool isStatTrak, bool isSouvenir)
        {
            return new Skin(config.Id, id, floatValue, 0f, isStatTrak, isSouvenir);
        }
    }
}
