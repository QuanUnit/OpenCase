using System.Collections.Generic;
using Features.Skins.Data;
using Shared.Economy;

namespace Features.Upgrade.Data
{
    public class UpgradeOffer
    {
        public IReadOnlyList<Skin> Sources { get; private set; }
        public Skin Target { get; private set; }
        public Money SourcesPrice { get; private set; }
        public Money Extra { get; private set; }
        public float Chance { get; private set; }

        public UpgradeOffer(IReadOnlyList<Skin> sources, Skin target, Money sourcesPrice, Money extra, float chance)
        {
            Sources = sources;
            Target = target;
            SourcesPrice = sourcesPrice;
            Extra = extra;
            Chance = chance;
        }
    }
}
