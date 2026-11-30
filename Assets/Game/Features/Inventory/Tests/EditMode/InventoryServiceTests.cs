using System;
using System.Collections.Generic;
using Features.Inventory.Data;
using Features.Inventory.Services;
using Features.Skins.Data;
using NUnit.Framework;
using Shared.Economy;
using UnityEngine;
using Shared.Identifiers;

namespace Features.Inventory.Tests.EditMode
{
    public class InventoryServiceTests
    {
        private Skin CreateSkin()
        {
            return new Skin(EntityIds.CreateUnique<SkinId>("TestSkin"), EntityIds.CreateUnique<SkinInstanceId>(SkinInstanceId.EntityName), 0.1f, new Money(500), false, false);
        }

        [Test]
        public void Add_Skin_RaisesChangedAndStores()
        {
            var inventory = new InventoryService();
            var skin = CreateSkin();
            var changes = new List<InventoryChange>();
            inventory.Changed += changes.Add;

            inventory.Add(skin);

            Assert.AreEqual(1, changes.Count);
            Assert.AreEqual(1, changes[0].Added.Count);
            Assert.AreSame(skin, changes[0].Added[0]);
            Assert.AreEqual(0, changes[0].Removed.Count);
            Assert.AreSame(skin, inventory.Get(skin.Id));
        }

        [Test]
        public void Add_SameIdTwice_Throws()
        {
            var inventory = new InventoryService();
            var skin = CreateSkin();
            inventory.Add(skin);

            Assert.Throws<ArgumentException>(() => inventory.Add(skin));
        }

        [Test]
        public void Remove_ExistingSkin_ReturnsTrueAndRaisesChanged()
        {
            var inventory = new InventoryService();
            var skin = CreateSkin();
            var changes = new List<InventoryChange>();
            inventory.Add(skin);
            inventory.Changed += changes.Add;

            var result = inventory.Remove(skin);

            Assert.IsTrue(result == true);
            Assert.AreEqual(1, changes.Count);
            Assert.AreSame(skin, changes[0].Removed[0]);
            Assert.AreEqual(0, changes[0].Added.Count);
            Assert.IsTrue(inventory.TryGet(skin.Id, out _) == false);
        }

        [Test]
        public void Remove_MissingId_ReturnsFalseAndDoesNotRaise()
        {
            var inventory = new InventoryService();
            var raised = false;
            inventory.Changed += change => raised = true;

            var result = inventory.Remove(EntityIds.CreateUnique<SkinInstanceId>(SkinInstanceId.EntityName));

            Assert.IsTrue(result == false);
            Assert.IsTrue(raised == false);
        }

        [Test]
        public void Get_MissingId_ThrowsMissingReferenceException()
        {
            var inventory = new InventoryService();

            Assert.Throws<MissingReferenceException>(() => inventory.Get(EntityIds.CreateUnique<SkinInstanceId>(SkinInstanceId.EntityName)));
        }

        [Test]
        public void TryGet_MissingId_ReturnsFalse()
        {
            var inventory = new InventoryService();

            var result = inventory.TryGet(EntityIds.CreateUnique<SkinInstanceId>(SkinInstanceId.EntityName), out _);

            Assert.IsTrue(result == false);
        }

        [Test]
        public void AddRange_ThreeSkins_RaisesChangedOnce()
        {
            var inventory = new InventoryService();
            var skins = new[] { CreateSkin(), CreateSkin(), CreateSkin() };
            var changes = new List<InventoryChange>();
            inventory.Changed += changes.Add;

            inventory.AddRange(skins);

            Assert.AreEqual(1, changes.Count);
            Assert.AreEqual(3, changes[0].Added.Count);
            Assert.AreEqual(0, changes[0].Removed.Count);
            Assert.AreEqual(3, inventory.Count);
        }

        [Test]
        public void AddRange_Empty_DoesNotRaise()
        {
            var inventory = new InventoryService();
            var raised = false;
            inventory.Changed += change => raised = true;

            inventory.AddRange(new Skin[0]);

            Assert.IsTrue(raised == false);
        }

        [Test]
        public void RemoveRange_WithMissingSkin_ReturnsOnlyRemoved()
        {
            var inventory = new InventoryService();
            var present = CreateSkin();
            var missing = CreateSkin();
            var changes = new List<InventoryChange>();
            inventory.Add(present);
            inventory.Changed += changes.Add;

            var removed = inventory.RemoveRange(new[] { present, missing });

            Assert.AreEqual(1, removed.Count);
            Assert.AreSame(present, removed[0]);
            Assert.AreEqual(1, changes.Count);
            Assert.AreEqual(1, changes[0].Removed.Count);
            Assert.AreEqual(0, inventory.Count);
        }

        [Test]
        public void RemoveRange_NothingRemoved_DoesNotRaise()
        {
            var inventory = new InventoryService();
            var raised = false;
            inventory.Changed += change => raised = true;

            var removed = inventory.RemoveRange(new[] { CreateSkin() });

            Assert.AreEqual(0, removed.Count);
            Assert.IsTrue(raised == false);
        }

        [Test]
        public void Replace_RaisesChangedOnce()
        {
            var inventory = new InventoryService();
            var first = CreateSkin();
            var second = CreateSkin();
            var missing = CreateSkin();
            var target = CreateSkin();
            inventory.AddRange(new[] { first, second });
            var changes = new List<InventoryChange>();
            inventory.Changed += changes.Add;

            var removed = inventory.Replace(new[] { first, second, missing }, new[] { target });

            Assert.AreEqual(2, removed.Count);
            Assert.AreEqual(1, changes.Count);
            Assert.AreEqual(2, changes[0].Removed.Count);
            Assert.AreEqual(1, changes[0].Added.Count);
            Assert.AreSame(target, changes[0].Added[0]);
            Assert.AreEqual(1, inventory.Count);
            Assert.IsTrue(inventory.TryGet(target.Id, out _) == true);
        }

        [Test]
        public void Replace_NothingRemovedOrAdded_DoesNotRaise()
        {
            var inventory = new InventoryService();
            var raised = false;
            inventory.Changed += change => raised = true;

            var removed = inventory.Replace(new[] { CreateSkin() }, Array.Empty<Skin>());

            Assert.AreEqual(0, removed.Count);
            Assert.IsTrue(raised == false);
        }

        [Test]
        public void RemoveRange_ReturnedList_IsNotEventPayload()
        {
            var inventory = new InventoryService();
            var skin = CreateSkin();
            inventory.Add(skin);
            var changes = new List<InventoryChange>();
            inventory.Changed += changes.Add;

            var removed = inventory.RemoveRange(new[] { skin });

            Assert.AreNotSame(changes[0].Removed, removed);
            Assert.IsTrue(removed is IList<Skin> list && list.IsReadOnly == true);
        }

        [Test]
        public void Clear_WithSkins_RaisesChangedOnceWithAllRemoved()
        {
            var inventory = new InventoryService();
            inventory.AddRange(new[] { CreateSkin(), CreateSkin() });
            var changes = new List<InventoryChange>();
            inventory.Changed += changes.Add;

            inventory.Clear();

            Assert.AreEqual(1, changes.Count);
            Assert.AreEqual(2, changes[0].Removed.Count);
            Assert.AreEqual(0, inventory.Count);
        }

        [Test]
        public void Clear_Empty_DoesNotRaise()
        {
            var inventory = new InventoryService();
            var raised = false;
            inventory.Changed += change => raised = true;

            inventory.Clear();

            Assert.IsTrue(raised == false);
        }
    }
}
