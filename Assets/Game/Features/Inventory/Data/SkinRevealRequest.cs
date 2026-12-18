using System.Collections.Generic;
using Features.Skins.Data;
using Shared.Economy;

namespace Features.Inventory.Data
{
    public class SkinRevealRequest
    {
        public IReadOnlyList<Skin> Skins { get; }
        public SkinRevealKind Kind { get; }
        public IReadOnlyList<Skin> Inputs { get; }
        public Money Extra { get; }

        public SkinRevealRequest(IReadOnlyList<Skin> skins, SkinRevealKind kind, IReadOnlyList<Skin> inputs, Money extra)
        {
            Skins = skins;
            Kind = kind;
            Inputs = inputs;
            Extra = extra;
        }
    }
}
