using System;
using System.Collections.Generic;
using System.Linq;
using Features.Inventory.Data;
using Features.Skins.Data;
using UnityEngine;

namespace Features.Inventory.Services
{
    public class InventoryService : IInventoryService
    {
        public event Action<InventoryChange> Changed;

        public IEnumerable<Skin> AllSkins => _skins.Values;
        public int Count => _skins.Count;

        private Dictionary<SkinInstanceId, Skin> _skins = new Dictionary<SkinInstanceId, Skin>();

        public void Add(Skin skin)
        {
            _skins.Add(skin.Id, skin);
            Changed?.Invoke(new InventoryChange(new[] { skin }, Array.Empty<Skin>()));
        }

        public void AddRange(IReadOnlyList<Skin> skins)
        {
            if (skins.Count == 0)
            {
                return;
            }

            var added = skins.ToArray();

            foreach (var skin in added)
            {
                _skins.Add(skin.Id, skin);
            }

            Changed?.Invoke(new InventoryChange(added, Array.Empty<Skin>()));
        }

        public bool Remove(Skin skin)
        {
            return Remove(skin.Id);
        }

        public bool Remove(SkinInstanceId id)
        {
            if (_skins.Remove(id, out var skin))
            {
                Changed?.Invoke(new InventoryChange(Array.Empty<Skin>(), new[] { skin }));
                return true;
            }

            return false;
        }

        public IReadOnlyList<Skin> RemoveRange(IReadOnlyList<Skin> skins)
        {
            var removed = new List<Skin>(skins.Count);

            foreach (var skin in skins)
            {
                if (_skins.Remove(skin.Id, out var existing) == true)
                {
                    removed.Add(existing);
                }
            }

            if (removed.Count > 0)
            {
                Changed?.Invoke(new InventoryChange(Array.Empty<Skin>(), removed));
            }

            return removed;
        }

        public void Clear()
        {
            if (_skins.Count == 0)
            {
                return;
            }

            var removed = _skins.Values.ToArray();

            _skins.Clear();

            Changed?.Invoke(new InventoryChange(Array.Empty<Skin>(), removed));
        }

        public Skin Get(SkinInstanceId id)
        {
            var has = TryGet(id, out var skin);

            if (has == false)
            {
                throw new MissingReferenceException($"Skin with id {id} is missing in inventory");
            }

            return skin;
        }

        public bool TryGet(SkinInstanceId id, out Skin skin)
        {
            return _skins.TryGetValue(id, out skin);
        }
    }
}