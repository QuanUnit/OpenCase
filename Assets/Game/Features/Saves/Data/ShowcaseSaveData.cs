using System;
using System.Collections.Generic;

namespace Features.Saves.Data
{
    [Serializable]
    public class ShowcaseSaveData
    {
        public int PurchasedSlots;
        public int BankLevel;
        public List<ShowcaseSlotSaveData> Slots;
        public double BankCents;
        public long LastAccrualUtcTicks;
    }
}
