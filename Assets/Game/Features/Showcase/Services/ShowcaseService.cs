using System;
using System.Collections.Generic;
using Features.Inventory.Data;
using Features.Inventory.Services;
using Features.Showcase.Configs;
using Features.Showcase.Data;
using Features.Skins.Data;
using Features.Skins.Services;
using Features.Wallet.Services;
using Shared.Economy;
using Shared.Tools.Clock;
using UnityEngine;
using Zenject;

namespace Features.Showcase.Services
{
    public class ShowcaseService : IShowcaseService, ITickable, IDisposable
    {
        public event Action SlotsChanged;
        public event Action BankChanged;

        public IReadOnlyList<ShowcaseSlot> Slots => _slots;
        public int MaxSlotsCount => _config.StartSlotsCount + _config.SlotPrices.Count;
        public int BankLevel => _bankLevel;
        public Money Bank => ToMoneyFloor(_bankCents);
        public Money BankCapacity => _config.BankLevels[_bankLevel - 1].Capacity;
        public Money IncomePerHour => ToMoneyFloor(GetIncomeCentsPerHour());
        public bool IsBankBadgeVisible => _bankCents >= 1d && _bankCents >= GetBankCapacityCents() * ToDouble(_config.BankBadgeShare);

        private readonly ShowcaseConfig _config;
        private readonly IInventoryService _inventoryService;
        private readonly ISkinLockService _skinLockService;
        private readonly ISkinSellService _skinSellService;
        private readonly ISkinsDatabaseService _skinsDatabaseService;
        private readonly IWallet<Money> _wallet;
        private readonly IWallClock _wallClock;
        private readonly List<ShowcaseSlot> _slots = new List<ShowcaseSlot>();
        private readonly List<Skin> _slotSkins = new List<Skin>();

        private int _purchasedSlots;
        private int _bankLevel;
        private double _bankCents;
        private DateTime _lastAccrualUtc;
        private float _secondsSinceAccrual;

        public ShowcaseService(
            ShowcaseConfig config,
            IInventoryService inventoryService,
            ISkinLockService skinLockService,
            ISkinSellService skinSellService,
            ISkinsDatabaseService skinsDatabaseService,
            IWallet<Money> wallet,
            IWallClock wallClock)
        {
            _config = config;
            _inventoryService = inventoryService;
            _skinLockService = skinLockService;
            _skinSellService = skinSellService;
            _skinsDatabaseService = skinsDatabaseService;
            _wallet = wallet;
            _wallClock = wallClock;

            SetStartState();

            _inventoryService.Changed += InventoryChangedHandle;
        }

        public void Dispose()
        {
            _inventoryService.Changed -= InventoryChangedHandle;
        }

        public void Tick()
        {
            _secondsSinceAccrual += Time.unscaledDeltaTime;

            if (_secondsSinceAccrual < _config.AccrualIntervalSeconds)
            {
                return;
            }

            _secondsSinceAccrual = 0f;

            Accrue();
        }

        public Money GetSlotIncomePerHour(int slotIndex)
        {
            return ToMoneyFloor(GetSlotIncomeCentsPerHour(slotIndex));
        }

        public Money GetIncomePerHour(Skin skin)
        {
            return ToMoneyFloor(GetIncomeCentsPerHour(skin));
        }

        public bool TryGetSkin(int slotIndex, out Skin skin)
        {
            skin = _slotSkins[slotIndex];

            return skin != null;
        }

        public void Place(int slotIndex, Skin skin)
        {
            if (_inventoryService.TryGet(skin.Id, out _) == false)
            {
                return;
            }

            var target = _slots[slotIndex];

            if (target.SkinId == skin.Id)
            {
                return;
            }

            Accrue();

            var sourceIndex = FindSlotIndex(skin.Id);

            if (sourceIndex >= 0)
            {
                SetSlot(sourceIndex, null);
            }

            if (target.IsEmpty == false)
            {
                _skinLockService.Unlock(target.SkinId);
            }

            SetSlot(slotIndex, skin);
            _skinLockService.Lock(skin.Id);

            SlotsChanged?.Invoke();
        }

        public void Remove(int slotIndex)
        {
            var slot = _slots[slotIndex];

            if (slot.IsEmpty == true)
            {
                return;
            }

            Accrue();

            SetSlot(slotIndex, null);
            _skinLockService.Unlock(slot.SkinId);

            SlotsChanged?.Invoke();
        }

        public bool TryGetNextSlotPrice(out Money price)
        {
            var slotPrices = _config.SlotPrices;

            if (_purchasedSlots >= slotPrices.Count)
            {
                price = default(Money);

                return false;
            }

            price = slotPrices[_purchasedSlots];

            return true;
        }

        public bool TryBuySlot()
        {
            if (TryGetNextSlotPrice(out var price) == false || _wallet.TrySpend(price) == false)
            {
                return false;
            }

            _purchasedSlots++;
            AddSlot(null);

            SlotsChanged?.Invoke();

            return true;
        }

        public bool TryGetNextBankLevel(out ShowcaseBankLevel level)
        {
            if (_bankLevel >= _config.BankLevels.Count)
            {
                level = default(ShowcaseBankLevel);

                return false;
            }

            level = _config.BankLevels[_bankLevel];

            return true;
        }

        public bool TryUpgradeBank()
        {
            if (TryGetNextBankLevel(out var level) == false || _wallet.IsEnoughForSpend(level.UpgradeCost) == false)
            {
                return false;
            }

            Accrue();

            _wallet.Spend(level.UpgradeCost);
            _bankLevel++;

            BankChanged?.Invoke();

            return true;
        }

        public void Accrue()
        {
            var bankBefore = Bank;

            AccrueSilently();

            if (Bank != bankBefore)
            {
                BankChanged?.Invoke();
            }
        }

        public Money Collect()
        {
            Accrue();

            var collected = Bank;

            if (collected.IsPositive == false)
            {
                return default(Money);
            }

            _bankCents -= collected.Cents;
            _wallet.Add(collected);

            BankChanged?.Invoke();

            return collected;
        }

        public ShowcaseSnapshot CreateSnapshot()
        {
            var slots = new List<ShowcaseSlotSnapshot>(_slots.Count);

            foreach (var slot in _slots)
            {
                slots.Add(new ShowcaseSlotSnapshot(slot.SkinId));
            }

            return new ShowcaseSnapshot(_purchasedSlots, _bankLevel, slots, _bankCents, _lastAccrualUtc);
        }

        public void Restore(ShowcaseSnapshot snapshot)
        {
            UnlockAll();

            _purchasedSlots = Mathf.Clamp(snapshot.PurchasedSlots, 0, _config.SlotPrices.Count);
            _bankLevel = Mathf.Clamp(snapshot.BankLevel, 1, _config.BankLevels.Count);
            ClearSlots();

            var slotsCount = _config.StartSlotsCount + _purchasedSlots;

            for (var index = 0; index < slotsCount; index++)
            {
                RestoreSlot(snapshot.Slots, index);
            }

            _bankCents = Math.Max(snapshot.BankCents, 0d);
            _lastAccrualUtc = snapshot.LastAccrualUtc;
            _secondsSinceAccrual = 0f;

            AccrueSilently();

            SlotsChanged?.Invoke();
            BankChanged?.Invoke();
        }

        public void Reset()
        {
            UnlockAll();
            SetStartState();

            SlotsChanged?.Invoke();
            BankChanged?.Invoke();
        }

        private void RestoreSlot(IReadOnlyList<ShowcaseSlotSnapshot> slots, int index)
        {
            if (index >= slots.Count)
            {
                AddSlot(null);

                return;
            }

            var saved = slots[index];

            if (saved.SkinId == null || FindSlotIndex(saved.SkinId) >= 0 || _inventoryService.TryGet(saved.SkinId, out var skin) == false)
            {
                AddSlot(null);

                return;
            }

            AddSlot(skin);
            _skinLockService.Lock(skin.Id);
        }

        private void AddSlot(Skin skin)
        {
            _slots.Add(new ShowcaseSlot(skin?.Id));
            _slotSkins.Add(skin);
        }

        private void SetSlot(int slotIndex, Skin skin)
        {
            _slots[slotIndex] = new ShowcaseSlot(skin?.Id);
            _slotSkins[slotIndex] = skin;
        }

        private void ClearSlots()
        {
            _slots.Clear();
            _slotSkins.Clear();
        }

        private void AccrueSilently()
        {
            var now = _wallClock.UtcNow;
            var elapsed = now - _lastAccrualUtc;

            if (elapsed <= TimeSpan.Zero)
            {
                return;
            }

            _lastAccrualUtc = now;

            var capacity = GetBankCapacityCents();

            if (_bankCents >= capacity)
            {
                return;
            }

            _bankCents = Math.Min(_bankCents + GetIncomeCentsPerHour() * elapsed.TotalHours, capacity);
        }

        private double GetBankCapacityCents()
        {
            return BankCapacity.Cents;
        }

        private void SetStartState()
        {
            _purchasedSlots = 0;
            _bankLevel = 1;
            _bankCents = 0d;
            _lastAccrualUtc = _wallClock.UtcNow;
            _secondsSinceAccrual = 0f;
            ClearSlots();

            for (var index = 0; index < _config.StartSlotsCount; index++)
            {
                AddSlot(null);
            }
        }

        private void UnlockAll()
        {
            foreach (var slot in _slots)
            {
                if (slot.IsEmpty == false)
                {
                    _skinLockService.Unlock(slot.SkinId);
                }
            }
        }

        private int FindSlotIndex(SkinInstanceId skinId)
        {
            for (var index = 0; index < _slots.Count; index++)
            {
                if (_slots[index].SkinId == skinId)
                {
                    return index;
                }
            }

            return -1;
        }

        private Money GetSellPrice(Skin skin)
        {
            return _skinSellService.GetSellPrice(skin);
        }

        private double GetIncomeCentsPerHour()
        {
            var total = 0d;

            for (var index = 0; index < _slots.Count; index++)
            {
                total += GetSlotIncomeCentsPerHour(index);
            }

            return total;
        }

        private double GetSlotIncomeCentsPerHour(int slotIndex)
        {
            if (TryGetSkin(slotIndex, out var skin) == false)
            {
                return 0d;
            }

            return GetIncomeCentsPerHour(skin);
        }

        private double GetIncomeCentsPerHour(Skin skin)
        {
            var price = (double)GetSellPrice(skin).Cents / MoneyMath.CentsPerUnit;
            var income = Math.Pow(price, ToDouble(_config.IncomePriceExponent)) * MoneyMath.CentsPerUnit * ToDouble(_config.IncomeFactor);

            if (_skinsDatabaseService.GetSkinWear(skin) == Wear.FactoryNew)
            {
                income *= ToDouble(_config.FactoryNewMultiplier);
            }

            if (skin.IsStatTrak == true || skin.IsSouvenir == true)
            {
                income *= ToDouble(_config.FinishMultiplier);
            }

            if (_skinsDatabaseService.GetSkinRarity(skin) == Rarity.RareSpecial)
            {
                income *= ToDouble(_config.RareSpecialMultiplier);
            }

            return income;
        }

        private double ToDouble(float value)
        {
            return (double)(decimal)value;
        }

        private Money ToMoneyFloor(double cents)
        {
            return new Money((long)Math.Floor(cents));
        }

        private void InventoryChangedHandle(InventoryChange change)
        {
            var isChanged = false;

            foreach (var skin in change.Removed)
            {
                var slotIndex = FindSlotIndex(skin.Id);

                if (slotIndex < 0)
                {
                    continue;
                }

                if (isChanged == false)
                {
                    Accrue();
                }

                SetSlot(slotIndex, null);
                _skinLockService.Unlock(skin.Id);
                isChanged = true;
            }

            if (isChanged == true)
            {
                SlotsChanged?.Invoke();
            }
        }
    }
}
