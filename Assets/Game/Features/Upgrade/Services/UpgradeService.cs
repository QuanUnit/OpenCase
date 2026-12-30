using System;
using System.Collections.Generic;
using System.Linq;
using Features.Inventory.Services;
using Features.Skins.Configs;
using Features.Skins.Data;
using Features.Skins.Services;
using Features.Upgrade.Configs;
using Features.Upgrade.Data;
using Features.Wallet.Services;
using Shared.Economy;
using Shared.Economy.Stakes;
using Shared.Tools.Random;

namespace Features.Upgrade.Services
{
    public class UpgradeService : IUpgradeService
    {
        private readonly UpgradeConfig _config;
        private readonly ISkinsDatabaseService _skinsDatabaseService;
        private readonly ISkinFactory _skinFactory;
        private readonly IInventoryService _inventoryService;
        private readonly IRandomSource _random;
        private readonly IWallet<Money> _wallet;
        private readonly IStakeNotifier _stakeNotifier;

        public IReadOnlyList<float> Multipliers => _config.Multipliers;

        public UpgradeService(UpgradeConfig config, ISkinsDatabaseService skinsDatabaseService, ISkinFactory skinFactory, IInventoryService inventoryService, IRandomSource random, IWallet<Money> wallet, IStakeNotifier stakeNotifier)
        {
            _config = config;
            _skinsDatabaseService = skinsDatabaseService;
            _skinFactory = skinFactory;
            _inventoryService = inventoryService;
            _random = random;
            _wallet = wallet;
            _stakeNotifier = stakeNotifier;
        }

        public Money GetSourcesPrice(IReadOnlyList<Skin> sources)
        {
            return MoneyMath.Sum(sources.Select(source => source.Price));
        }

        public IReadOnlyList<Skin> CreateTargets(IReadOnlyList<Skin> sources, float multiplier)
        {
            var targets = new List<Skin>();
            var sourcesPrice = GetSourcesPrice(sources);

            if (sourcesPrice <= default(Money))
            {
                return targets;
            }

            var targetPrice = sourcesPrice * multiplier;
            var lowerPrice = targetPrice * (1f - _config.PriceTolerance);
            var minPrice = MoneyMath.Max(lowerPrice, sourcesPrice);
            var maxPrice = targetPrice * (1f + _config.PriceTolerance);

            var candidates = GetCandidates(minPrice, maxPrice);

            foreach (var candidate in candidates)
            {
                if (targets.Count >= _config.TargetsCount)
                {
                    break;
                }

                var target = FindClosestTarget(candidate, sourcesPrice, minPrice, maxPrice, targetPrice);

                if (target != null)
                {
                    targets.Add(target);
                }
            }

            targets.Sort((first, second) => first.Price.CompareTo(second.Price));

            return targets;
        }

        public float GetChance(IReadOnlyList<Skin> sources, Skin target, Money extra)
        {
            var chance = (float)MoneyMath.Ratio(GetSourcesPrice(sources) + extra, target.Price);

            return Math.Min(chance, _config.MaxChance);
        }

        public Money GetMaxExtra(IReadOnlyList<Skin> sources, Skin target)
        {
            var extraForMaxChance = MoneyMath.MultiplyFloor(target.Price, _config.MaxChance) - GetSourcesPrice(sources);
            var maxExtra = MoneyMath.Min(extraForMaxChance, _wallet.Current);

            return MoneyMath.Max(maxExtra, default(Money));
        }

        public UpgradeOffer CreateOffer(IReadOnlyList<Skin> sources, Skin target, Money extra)
        {
            var offerSources = sources.ToList();
            var maxExtra = GetMaxExtra(offerSources, target);
            var clampedExtra = MoneyMath.Clamp(extra, default(Money), maxExtra);
            var chance = GetChance(offerSources, target, clampedExtra);

            return new UpgradeOffer(offerSources, target, GetSourcesPrice(offerSources), clampedExtra, chance);
        }

        public UpgradeResult Upgrade(UpgradeOffer offer)
        {
            if (offer.Sources.Count == 0)
            {
                return UpgradeResult.Rejected;
            }

            foreach (var source in offer.Sources)
            {
                if (_inventoryService.TryGet(source.Id, out _) == false)
                {
                    return UpgradeResult.Rejected;
                }
            }

            if (offer.Extra > default(Money) && _wallet.TrySpend(offer.Extra) == false)
            {
                return UpgradeResult.Rejected;
            }

            var isSuccess = _random.Roll(offer.Chance);

            if (isSuccess == true)
            {
                _inventoryService.Replace(offer.Sources, new[] { offer.Target });
                NotifyStake(offer);

                return UpgradeResult.Success;
            }

            _inventoryService.RemoveRange(offer.Sources);
            NotifyStake(offer);

            return UpgradeResult.Lost;
        }

        private void NotifyStake(UpgradeOffer offer)
        {
            _stakeNotifier.Notify(StakeSource.Upgrade, offer.SourcesPrice + offer.Extra, 1);
        }

        private List<SkinConfig> GetCandidates(Money minPrice, Money maxPrice)
        {
            var candidates = new List<SkinConfig>(_skinsDatabaseService.GetByPriceOverlap(minPrice, maxPrice));

            candidates.Shuffle(_random);

            if (candidates.Count > _config.MaxCandidates)
            {
                candidates.RemoveRange(_config.MaxCandidates, candidates.Count - _config.MaxCandidates);
            }

            return candidates;
        }

        private Skin FindClosestTarget(SkinConfig candidate, Money sourcePrice, Money minPrice, Money maxPrice, Money targetPrice)
        {
            var hasClosest = false;
            var closestFloat = 0f;
            var closestIsStatTrak = false;
            var closestIsSouvenir = false;
            var closestDistance = long.MaxValue;

            for (var attempt = 0; attempt < _config.TargetAttempts; attempt++)
            {
                var isStatTrak = _skinFactory.RollStatTrak(candidate);
                var isSouvenir = _skinFactory.RollSouvenir(candidate);
                var floatValue = _skinFactory.RollFloat();
                var price = _skinFactory.CalculatePrice(candidate, floatValue, isStatTrak, isSouvenir);

                if (price <= sourcePrice || price < minPrice || price > maxPrice)
                {
                    continue;
                }

                var distance = Math.Abs((price - targetPrice).Cents);

                if (distance < closestDistance)
                {
                    hasClosest = true;
                    closestFloat = floatValue;
                    closestIsStatTrak = isStatTrak;
                    closestIsSouvenir = isSouvenir;
                    closestDistance = distance;
                }
            }

            if (hasClosest == false)
            {
                return null;
            }

            return _skinFactory.Create(candidate, closestFloat, closestIsStatTrak, closestIsSouvenir);
        }
    }
}
