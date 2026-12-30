using System;
using System.Collections.Generic;
using Features.Cases.Data;
using Features.Cases.Services;
using Features.Saves.Data;

namespace Features.Saves.Services.Sections
{
    public class FreeOpeningsSave : ISaveReader, ISaveWriter, IDisposable
    {
        public event Action<SaveUrgency> Changed;

        private readonly IFreeCaseOpeningsService _freeCaseOpeningsService;

        public FreeOpeningsSave(IFreeCaseOpeningsService freeCaseOpeningsService)
        {
            _freeCaseOpeningsService = freeCaseOpeningsService;

            _freeCaseOpeningsService.Changed += FreeOpeningsChangedHandle;
        }

        public void Dispose()
        {
            _freeCaseOpeningsService.Changed -= FreeOpeningsChangedHandle;
        }

        public void Write(GameSaveData data)
        {
            var records = _freeCaseOpeningsService.CreateRecords();
            var freeOpenings = new List<FreeOpeningSaveData>(records.Count);

            foreach (var record in records)
            {
                freeOpenings.Add(new FreeOpeningSaveData
                {
                    CaseId = record.CaseId.Value,
                    Count = record.Count,
                    Price = record.Price
                });
            }

            data.FreeOpenings = freeOpenings;
        }

        public void Read(GameSaveData data)
        {
            if (data.FreeOpenings == null)
            {
                _freeCaseOpeningsService.Reset();

                return;
            }

            var records = new List<FreeCaseOpeningsRecord>(data.FreeOpenings.Count);

            foreach (var freeOpening in data.FreeOpenings)
            {
                if (freeOpening == null)
                {
                    continue;
                }

                records.Add(new FreeCaseOpeningsRecord(new CaseId(freeOpening.CaseId), freeOpening.Count, freeOpening.Price));
            }

            _freeCaseOpeningsService.Restore(records);
        }

        private void FreeOpeningsChangedHandle()
        {
            Changed?.Invoke(SaveUrgency.Immediate);
        }
    }
}
