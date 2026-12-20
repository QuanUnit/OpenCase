using System;
using System.Collections.Generic;
using Features.Inventory.Data;
using Features.Skins.Data;

namespace Features.Inventory.Services
{
    public class SkinLockService : ISkinLockService, IDisposable
    {
        public event Action Changed;

        private readonly IInventoryService _inventoryService;
        private readonly HashSet<SkinInstanceId> _lockedIds = new HashSet<SkinInstanceId>();

        public SkinLockService(IInventoryService inventoryService)
        {
            _inventoryService = inventoryService;
            _inventoryService.Changed += InventoryChangedHandle;
        }

        public void Dispose()
        {
            _inventoryService.Changed -= InventoryChangedHandle;
        }

        public bool IsLocked(SkinInstanceId id)
        {
            return _lockedIds.Contains(id);
        }

        public void Lock(SkinInstanceId id)
        {
            if (_lockedIds.Add(id) == true)
            {
                Changed?.Invoke();
            }
        }

        public void Unlock(SkinInstanceId id)
        {
            if (_lockedIds.Remove(id) == true)
            {
                Changed?.Invoke();
            }
        }

        private void InventoryChangedHandle(InventoryChange change)
        {
            var isChanged = false;

            foreach (var skin in change.Removed)
            {
                if (_lockedIds.Remove(skin.Id) == true)
                {
                    isChanged = true;
                }
            }

            if (isChanged == true)
            {
                Changed?.Invoke();
            }
        }
    }
}
