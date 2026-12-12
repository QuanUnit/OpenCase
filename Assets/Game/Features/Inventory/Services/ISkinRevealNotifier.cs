using System;
using System.Collections.Generic;
using Features.Skins.Data;

namespace Features.Inventory.Services
{
    public interface ISkinRevealNotifier
    {
        public event Action<IReadOnlyList<Skin>> Revealed;

        public void Notify(IReadOnlyList<Skin> skins);
    }
}
