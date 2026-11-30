using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using QCore.Tools.Extensions;
using QCore.Tools.Mathematics;
using Features.Skins.Configs;
using Shared.Economy;
using Shared.Tools.Random;
using Features.Skins.Data;
using Shared.Lifecycle;

namespace Features.Skins.Services
{
    public class SkinsDatabaseService : ISkinsDatabaseService, IInitializableService, IAssetsLoader
    {
        public IEnumerable<SkinConfig> AllSkinsConfigs => _skinsMap.Values;
        
        private readonly AllSkinsConfig _allSkinsConfig;
        private readonly SkinsGlobalSettingsConfig _skinsGlobalSettingsConfig;
        private readonly IRandomSource _random;

        private static readonly IReadOnlyList<SkinConfig> EmptyConfigs = Array.Empty<SkinConfig>();

        private Dictionary<SkinId, SkinConfig> _skinsMap;
        private Dictionary<(SkinCollectionId Collection, Rarity Rarity), List<SkinConfig>> _collectionIndex;
        private PriceEntry[] _priceEntries;
        private Money[] _prefixMaxPrices;

        public SkinsDatabaseService(AllSkinsConfig allSkinsConfig, SkinsGlobalSettingsConfig skinsGlobalSettingsConfig, IRandomSource random)
        {
            _allSkinsConfig = allSkinsConfig;
            _skinsGlobalSettingsConfig = skinsGlobalSettingsConfig;
            _random = random;
        }
        
        public async UniTask LoadAssets()
        {
            var tasks = new List<UniTask>(_allSkinsConfig.Skins.Count);

            foreach (var skin in _allSkinsConfig.Skins)
            {
                var task = skin.LoadAssets();
                tasks.Add(task);
            }

            await UniTask.WhenAll(tasks);
        }

        public void Init()
        {
            _skinsMap = _allSkinsConfig.Skins.ToDictionary(a => a.Id, b => b);

            BuildCollectionIndex();
            BuildPriceIndex();
        }

        public SkinConfig GetSkinConfigById(SkinId id)
        {
            return _skinsMap[id];
        }

        public bool TryGetSkinConfig(SkinId id, out SkinConfig config)
        {
            return _skinsMap.TryGetValue(id, out config);
        }

        public Wear GetSkinWear(Skin skin)
        {
            var floatValue = skin.FloatValue;

            foreach (var pair in _skinsGlobalSettingsConfig.WearValuesMap)
            {
                var range = pair.Value;
                
                if (range.InRange(floatValue))
                {
                    return pair.Key;
                }
            }

            return Wear.BattleScarred;
        }

        public Rarity GetSkinRarity(Skin skin)
        {
            var skinConfig = GetSkinConfigById(skin.ConfigId);
            return skinConfig.Rarity;
        }

        public SkinConfig GetRandomSkinConfig()
        {
            return _allSkinsConfig.Skins.GetRandom(_random);
        }

        public IReadOnlyList<SkinConfig> GetByPriceOverlap(Money min, Money max)
        {
            var result = new List<SkinConfig>();
            var upperBound = FindUpperBound(max);
            var start = FindStart(min, upperBound);

            for (var index = start; index < upperBound; index++)
            {
                var entry = _priceEntries[index];

                if (entry.MaxPrice >= min)
                {
                    result.Add(entry.Config);
                }
            }

            return result;
        }

        public IReadOnlyList<SkinConfig> GetByCollectionAndRarity(SkinCollectionId collection, Rarity rarity)
        {
            if (_collectionIndex.TryGetValue((collection, rarity), out var configs) == true)
            {
                return configs;
            }

            return EmptyConfigs;
        }

        public void ReleaseAssets()
        {
            foreach (var skin in _allSkinsConfig.Skins)
            {
                skin.ReleaseAssets();
            }
        }

        private void BuildCollectionIndex()
        {
            _collectionIndex = new Dictionary<(SkinCollectionId Collection, Rarity Rarity), List<SkinConfig>>();

            foreach (var config in _allSkinsConfig.Skins)
            {
                if (config.Collection.IsEmpty == true)
                {
                    continue;
                }

                var key = (config.Collection, config.Rarity);

                if (_collectionIndex.TryGetValue(key, out var list) == false)
                {
                    list = new List<SkinConfig>();
                    _collectionIndex.Add(key, list);
                }

                list.Add(config);
            }
        }

        private void BuildPriceIndex()
        {
            _priceEntries = _allSkinsConfig.Skins
                .Select(config => new PriceEntry(config, MoneyMath.FromUnits(config.Price.MinPrice), MoneyMath.FromUnits(config.Price.MaxPrice)))
                .OrderBy(entry => entry.MinPrice.Cents)
                .ToArray();

            _prefixMaxPrices = new Money[_priceEntries.Length];

            var runningMax = new Money(long.MinValue);

            for (var index = 0; index < _priceEntries.Length; index++)
            {
                runningMax = MoneyMath.Max(runningMax, _priceEntries[index].MaxPrice);
                _prefixMaxPrices[index] = runningMax;
            }
        }

        private int FindUpperBound(Money max)
        {
            var low = 0;
            var high = _priceEntries.Length;

            while (low < high)
            {
                var middle = (low + high) / 2;

                if (_priceEntries[middle].MinPrice <= max)
                {
                    low = middle + 1;
                }
                else
                {
                    high = middle;
                }
            }

            return low;
        }

        private int FindStart(Money min, int upperBound)
        {
            var low = 0;
            var high = upperBound;

            while (low < high)
            {
                var middle = (low + high) / 2;

                if (_prefixMaxPrices[middle] >= min)
                {
                    high = middle;
                }
                else
                {
                    low = middle + 1;
                }
            }

            return low;
        }

        private readonly struct PriceEntry
        {
            public readonly SkinConfig Config;
            public readonly Money MinPrice;
            public readonly Money MaxPrice;

            public PriceEntry(SkinConfig config, Money minPrice, Money maxPrice)
            {
                Config = config;
                MinPrice = minPrice;
                MaxPrice = maxPrice;
            }
        }
    }
}