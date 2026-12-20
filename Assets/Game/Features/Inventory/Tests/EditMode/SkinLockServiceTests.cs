using System;
using Features.Inventory.Services;
using Features.Skins.Data;
using NUnit.Framework;
using Shared.Economy;
using Shared.Identifiers;

namespace Features.Inventory.Tests.EditMode
{
    public class SkinLockServiceTests
    {
        private InventoryService _inventory;
        private SkinLockService _service;
        private int _changedCount;

        [SetUp]
        public void SetUp()
        {
            _inventory = new InventoryService();
            _service = new SkinLockService(_inventory);
            _changedCount = 0;
            _service.Changed += ChangedHandle;
        }

        [TearDown]
        public void TearDown()
        {
            _service.Changed -= ChangedHandle;
            _service.Dispose();
        }

        private void ChangedHandle()
        {
            _changedCount++;
        }

        private Skin AddSkin()
        {
            var skin = new Skin(EntityIds.CreateUnique<SkinId>("TestSkin"), EntityIds.CreateUnique<SkinInstanceId>(SkinInstanceId.EntityName), 0.1f, MoneyMath.FromUnits(1f), false, false);
            _inventory.Add(skin);

            return skin;
        }

        [Test]
        public void Lock_Skin_IsLockedTrueAndChangedRaisedOnce()
        {
            var skin = AddSkin();

            _service.Lock(skin.Id);

            Assert.IsTrue(_service.IsLocked(skin.Id) == true);
            Assert.AreEqual(1, _changedCount);
        }

        [Test]
        public void Lock_AlreadyLocked_ChangedNotRaised()
        {
            var skin = AddSkin();
            _service.Lock(skin.Id);
            _changedCount = 0;

            _service.Lock(skin.Id);

            Assert.IsTrue(_service.IsLocked(skin.Id) == true);
            Assert.AreEqual(0, _changedCount);
        }

        [Test]
        public void Unlock_LockedSkin_IsLockedFalseAndChangedRaised()
        {
            var skin = AddSkin();
            _service.Lock(skin.Id);
            _changedCount = 0;

            _service.Unlock(skin.Id);

            Assert.IsTrue(_service.IsLocked(skin.Id) == false);
            Assert.AreEqual(1, _changedCount);
        }

        [Test]
        public void Unlock_NotLocked_ChangedNotRaised()
        {
            var skin = AddSkin();

            _service.Unlock(skin.Id);

            Assert.IsTrue(_service.IsLocked(skin.Id) == false);
            Assert.AreEqual(0, _changedCount);
        }

        private void AssertRemovalUnlocks(Action<Skin> remove)
        {
            var skin = AddSkin();
            _service.Lock(skin.Id);
            _changedCount = 0;

            remove(skin);

            Assert.IsTrue(_service.IsLocked(skin.Id) == false);
            Assert.AreEqual(1, _changedCount);
        }

        [Test]
        public void InventoryRemove_LockedSkinViaRemove_Unlocked()
        {
            AssertRemovalUnlocks(skin => _inventory.Remove(skin));
        }

        [Test]
        public void InventoryRemove_LockedSkinViaRemoveRange_Unlocked()
        {
            AssertRemovalUnlocks(skin => _inventory.RemoveRange(new[] { skin }));
        }

        [Test]
        public void InventoryRemove_LockedSkinViaReplace_Unlocked()
        {
            AssertRemovalUnlocks(skin => _inventory.Replace(new[] { skin }, Array.Empty<Skin>()));
        }

        [Test]
        public void InventoryRemove_LockedSkinViaClear_Unlocked()
        {
            AssertRemovalUnlocks(skin => _inventory.Clear());
        }

        [Test]
        public void InventoryRemove_NotLockedSkin_ChangedNotRaised()
        {
            var locked = AddSkin();
            var free = AddSkin();
            _service.Lock(locked.Id);
            _changedCount = 0;

            _inventory.Remove(free);

            Assert.IsTrue(_service.IsLocked(locked.Id) == true);
            Assert.AreEqual(0, _changedCount);
        }
    }
}
