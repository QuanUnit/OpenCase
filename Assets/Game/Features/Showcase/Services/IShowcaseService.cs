using System;
using System.Collections.Generic;
using Features.Showcase.Data;
using Features.Skins.Data;
using Shared.Economy;

namespace Features.Showcase.Services
{
    public interface IShowcaseService
    {
        public event Action SlotsChanged;
        public event Action BankChanged;

        public IReadOnlyList<ShowcaseSlot> Slots { get; }
        public int MaxSlotsCount { get; }
        public int BankLevel { get; }
        public Money Bank { get; }
        public Money BankCapacity { get; }
        public bool IsBankBadgeVisible { get; }
        public Money IncomePerHour { get; }

        public Money GetSlotIncomePerHour(int slotIndex);
        public Money GetIncomePerHour(Skin skin);
        public bool TryGetSkin(int slotIndex, out Skin skin);
        public void Place(int slotIndex, Skin skin);
        public void Remove(int slotIndex);
        public bool TryGetNextSlotPrice(out Money price);
        public bool TryBuySlot();
        public bool TryGetNextBankLevel(out ShowcaseBankLevel level);
        public bool TryUpgradeBank();
        public void Accrue();
        public Money Collect();
        public ShowcaseSnapshot CreateSnapshot();
        public void Restore(ShowcaseSnapshot snapshot);
        public void Reset();
    }
}
