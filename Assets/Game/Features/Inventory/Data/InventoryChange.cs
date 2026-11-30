using System.Collections.Generic;
using Features.Skins.Data;

namespace Features.Inventory.Data
{
    public readonly struct InventoryChange
    {
        public IReadOnlyList<Skin> Added { get; }
        public IReadOnlyList<Skin> Removed { get; }

        public InventoryChange(IReadOnlyList<Skin> added, IReadOnlyList<Skin> removed)
        {
            Added = added;
            Removed = removed;
        }
    }
}
