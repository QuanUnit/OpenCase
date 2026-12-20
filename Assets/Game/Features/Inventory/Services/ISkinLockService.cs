using System;
using Features.Skins.Data;

namespace Features.Inventory.Services
{
    public interface ISkinLockService
    {
        public event Action Changed;

        public bool IsLocked(SkinInstanceId id);
        public void Lock(SkinInstanceId id);
        public void Unlock(SkinInstanceId id);
    }
}
