using System.Collections.Generic;
using Features.Skins.Data;

namespace Features.Inventory.Data
{
    public class SkinRevealRequest
    {
        public IReadOnlyList<Skin> Skins { get; }
        public SkinRevealKind Kind { get; }

        public SkinRevealRequest(IReadOnlyList<Skin> skins, SkinRevealKind kind)
        {
            Skins = skins;
            Kind = kind;
        }
    }
}
