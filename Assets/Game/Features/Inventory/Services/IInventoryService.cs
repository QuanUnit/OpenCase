using System;
using System.Collections.Generic;
using Features.Inventory.Data;
using Features.Skins.Data;

namespace Features.Inventory.Services
{
    public interface IInventoryService
    {
        public event Action<InventoryChange> Changed;

        public IEnumerable<Skin> AllSkins { get; }
        public int Count { get; }

        public void Add(Skin skin);
        public void AddRange(IReadOnlyList<Skin> skins);
        public bool Remove(Skin skin);
        public bool Remove(SkinInstanceId id);
        public IReadOnlyList<Skin> RemoveRange(IReadOnlyList<Skin> skins);
        public IReadOnlyList<Skin> Replace(IReadOnlyList<Skin> removed, IReadOnlyList<Skin> added);
        public void Clear();
        public Skin Get(SkinInstanceId id);
        public bool TryGet(SkinInstanceId id, out Skin skin);
    }
}
