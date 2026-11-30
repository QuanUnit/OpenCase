using System.Collections.Generic;
using Features.Skins.Data;
using Features.Upgrade.Data;
using Shared.Economy;

namespace Features.Upgrade.Services
{
    public interface IUpgradeService
    {
        public IReadOnlyList<float> Multipliers { get; }

        public Money GetSourcesPrice(IReadOnlyList<Skin> sources);
        public IReadOnlyList<Skin> CreateTargets(IReadOnlyList<Skin> sources, float multiplier);
        public float GetChance(IReadOnlyList<Skin> sources, Skin target, Money extra);
        public Money GetMaxExtra(IReadOnlyList<Skin> sources, Skin target);
        public UpgradeOffer CreateOffer(IReadOnlyList<Skin> sources, Skin target, Money extra);
        public UpgradeResult Upgrade(UpgradeOffer offer);
    }
}
