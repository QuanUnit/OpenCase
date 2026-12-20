using System;
using System.Collections.Generic;
using Features.Showcase.Data;
using Features.Showcase.Services;
using Features.Skins.Data;
using Shared.Economy;

namespace Kernel.Tests.EditMode
{
    public class FakeShowcaseService : IShowcaseService
    {
        public event Action SlotsChanged;
        public event Action BankChanged;

        public IReadOnlyList<ShowcaseSlot> Slots => Array.Empty<ShowcaseSlot>();
        public int MaxSlotsCount => 0;
        public int BankLevel => 1;
        public Money Bank => default(Money);
        public Money BankCapacity => default(Money);
        public bool IsBankBadgeVisible => false;
        public Money IncomePerHour => default(Money);
        public int ResetCalls { get; private set; }

        public Money GetSlotIncomePerHour(int slotIndex)
        {
            return default(Money);
        }

        public bool TryGetSkin(int slotIndex, out Skin skin)
        {
            skin = null;

            return false;
        }

        public void Place(int slotIndex, Skin skin)
        {
        }

        public void Remove(int slotIndex)
        {
        }

        public bool TryGetNextSlotPrice(out Money price)
        {
            price = default(Money);

            return false;
        }

        public bool TryBuySlot()
        {
            return false;
        }

        public Money GetIncomePerHour(Skin skin)
        {
            return default(Money);
        }

        public bool TryGetNextBankLevel(out ShowcaseBankLevel level)
        {
            level = default(ShowcaseBankLevel);

            return false;
        }

        public bool TryUpgradeBank()
        {
            return false;
        }

        public void Accrue()
        {
        }

        public Money Collect()
        {
            return default(Money);
        }

        public ShowcaseSnapshot CreateSnapshot()
        {
            return default(ShowcaseSnapshot);
        }

        public void Restore(ShowcaseSnapshot snapshot)
        {
        }

        public void Reset()
        {
            ResetCalls++;
            SlotsChanged?.Invoke();
            BankChanged?.Invoke();
        }
    }
}
