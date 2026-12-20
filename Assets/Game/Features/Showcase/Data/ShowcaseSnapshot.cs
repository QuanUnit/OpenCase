using System;
using System.Collections.Generic;

namespace Features.Showcase.Data
{
    public readonly struct ShowcaseSnapshot
    {
        public int PurchasedSlots { get; }
        public int BankLevel { get; }
        public IReadOnlyList<ShowcaseSlotSnapshot> Slots { get; }
        public double BankCents { get; }
        public DateTime LastAccrualUtc { get; }

        public ShowcaseSnapshot(int purchasedSlots, int bankLevel, IReadOnlyList<ShowcaseSlotSnapshot> slots, double bankCents, DateTime lastAccrualUtc)
        {
            PurchasedSlots = purchasedSlots;
            BankLevel = bankLevel;
            Slots = slots;
            BankCents = bankCents;
            LastAccrualUtc = lastAccrualUtc;
        }
    }
}
