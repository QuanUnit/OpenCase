using Features.Cases.Configs;
using Features.Cases.Services;
using Features.OthersDrop.Configs;
using Features.Skins.Configs;
using Features.Skins.Data;
using Features.Skins.Services;
using QCore.Tools.Collections;
using Shared.Economy;
using Shared.Tools.Random;
using UnityEngine;

namespace Features.OthersDrop.Services
{
    public class OthersDropGenerator : IOthersDropGenerator
    {
        private readonly ICasesDatabaseService _casesDatabaseService;
        private readonly ISkinFactory _skinFactory;
        private readonly IRandomSource _random;
        private readonly OthersDropConfig _config;
        private readonly SkinsGlobalSettingsConfig _skinsGlobalSettings;

        private WeightedMap<WeightedMap<SkinConfig>> _cases;

        public OthersDropGenerator(
            ICasesDatabaseService casesDatabaseService,
            ISkinFactory skinFactory,
            IRandomSource random,
            OthersDropConfig config,
            SkinsGlobalSettingsConfig skinsGlobalSettings)
        {
            _casesDatabaseService = casesDatabaseService;
            _skinFactory = skinFactory;
            _random = random;
            _config = config;
            _skinsGlobalSettings = skinsGlobalSettings;
        }

        public bool TryNext(out Skin skin)
        {
            if (_cases == null)
            {
                _cases = CreateCasesMap();
            }

            skin = null;

            if (_cases.Entries.Count == 0)
            {
                return false;
            }

            var minPrice = MoneyMath.FromUnits(_config.MinDropPrice);

            for (var attempt = 0; attempt < _config.MaxGenerationAttempts; attempt++)
            {
                var skins = _cases.GetRandom(_random);
                var skinConfig = skins.GetRandom(_random);
                var floatValue = _skinFactory.RollFloat();
                var isStatTrak = _skinFactory.RollStatTrak(skinConfig);
                var isSouvenir = _skinFactory.RollSouvenir(skinConfig);
                var price = _skinFactory.CalculatePrice(skinConfig, floatValue, isStatTrak, isSouvenir);

                if (price <= minPrice)
                {
                    continue;
                }

                skin = _skinFactory.Create(skinConfig, floatValue, isStatTrak, isSouvenir);

                return true;
            }

            return false;
        }

        private WeightedMap<WeightedMap<SkinConfig>> CreateCasesMap()
        {
            var cases = new WeightedMap<WeightedMap<SkinConfig>>();
            var minPrice = MoneyMath.FromUnits(_config.MinDropPrice);

            foreach (var category in _casesDatabaseService.AllCases)
            {
                foreach (var caseConfig in category.Value)
                {
                    if (caseConfig.Price <= 0f)
                    {
                        continue;
                    }

                    var totalWeight = 0f;
                    var eligibleWeight = 0f;
                    var eligibleSkins = new WeightedMap<SkinConfig>();

                    foreach (var entry in caseConfig.SkinsMapEntries.Entries)
                    {
                        totalWeight += entry.Value;

                        if (GetMaxPossiblePrice(entry.Key) <= minPrice)
                        {
                            continue;
                        }

                        eligibleWeight += entry.Value;
                        eligibleSkins.Add(entry.Key, entry.Value);
                    }

                    if (eligibleWeight <= 0f)
                    {
                        continue;
                    }

                    cases.Add(eligibleSkins, eligibleWeight / totalWeight / caseConfig.Price);
                }
            }

            return cases;
        }

        private Money GetMaxPossiblePrice(SkinConfig config)
        {
            var price = Mathf.Max(config.Price.MinPrice, config.Price.MaxPrice);

            if (config.AvailableStatTrak == true)
            {
                price *= Mathf.Max(1f, _skinsGlobalSettings.PriceMultiplierByStatTrak);
            }

            if (config.AvailableSouvenir == true)
            {
                price *= Mathf.Max(1f, _skinsGlobalSettings.PriceMultiplierBySouvenir);
            }

            return MoneyMath.FromUnits(price);
        }
    }
}
