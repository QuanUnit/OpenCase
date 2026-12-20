using System;
using System.Collections.Generic;
using Features.Saves.Data;
using Features.Showcase.Data;
using Features.Showcase.Services;
using Features.Skins.Data;

namespace Features.Saves.Services.Sections
{
    public class ShowcaseSave : ISaveReader, ISaveWriter, IDisposable
    {
        public event Action<SaveUrgency> Changed;

        private readonly IShowcaseService _showcaseService;

        public ShowcaseSave(IShowcaseService showcaseService)
        {
            _showcaseService = showcaseService;

            _showcaseService.SlotsChanged += SlotsChangedHandle;
            _showcaseService.BankChanged += BankChangedHandle;
        }

        public void Dispose()
        {
            _showcaseService.SlotsChanged -= SlotsChangedHandle;
            _showcaseService.BankChanged -= BankChangedHandle;
        }

        public void Write(GameSaveData data)
        {
            var snapshot = _showcaseService.CreateSnapshot();
            var slots = new List<ShowcaseSlotSaveData>(snapshot.Slots.Count);

            foreach (var slot in snapshot.Slots)
            {
                slots.Add(new ShowcaseSlotSaveData
                {
                    SkinInstanceId = slot.SkinId == null ? string.Empty : slot.SkinId.Value
                });
            }

            data.Showcase = new ShowcaseSaveData
            {
                PurchasedSlots = snapshot.PurchasedSlots,
                BankLevel = snapshot.BankLevel,
                Slots = slots,
                BankCents = snapshot.BankCents,
                LastAccrualUtcTicks = snapshot.LastAccrualUtc.Ticks
            };
        }

        public void Read(GameSaveData data)
        {
            if (data.Showcase == null)
            {
                _showcaseService.Reset();

                return;
            }

            var records = data.Showcase.Slots ?? new List<ShowcaseSlotSaveData>();
            var slots = new List<ShowcaseSlotSnapshot>(records.Count);

            foreach (var record in records)
            {
                slots.Add(CreateSlot(record));
            }

            var ticks = Math.Clamp(data.Showcase.LastAccrualUtcTicks, DateTime.MinValue.Ticks, DateTime.MaxValue.Ticks);
            var lastAccrualUtc = new DateTime(ticks, DateTimeKind.Utc);

            _showcaseService.Restore(new ShowcaseSnapshot(data.Showcase.PurchasedSlots, data.Showcase.BankLevel, slots, data.Showcase.BankCents, lastAccrualUtc));
        }

        private ShowcaseSlotSnapshot CreateSlot(ShowcaseSlotSaveData record)
        {
            if (record == null)
            {
                return new ShowcaseSlotSnapshot(null);
            }

            var skinId = string.IsNullOrEmpty(record.SkinInstanceId) == true ? null : new SkinInstanceId(record.SkinInstanceId);

            return new ShowcaseSlotSnapshot(skinId);
        }

        private void SlotsChangedHandle()
        {
            Changed?.Invoke(SaveUrgency.Immediate);
        }

        private void BankChangedHandle()
        {
            Changed?.Invoke(SaveUrgency.Regular);
        }
    }
}
