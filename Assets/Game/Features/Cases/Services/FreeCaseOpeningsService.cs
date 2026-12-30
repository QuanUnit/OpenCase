using System;
using System.Collections.Generic;
using System.Linq;
using Features.Cases.Data;

namespace Features.Cases.Services
{
    public class FreeCaseOpeningsService : IFreeCaseOpeningsService
    {
        private readonly ICasesDatabaseService _casesDatabaseService;
        private readonly List<FreeCaseOpenings> _items = new List<FreeCaseOpenings>();

        public event Action Changed;

        public IReadOnlyList<FreeCaseOpenings> Items => _items;

        public int TotalCount => _items.Sum(item => item.Count);

        public FreeCaseOpeningsService(ICasesDatabaseService casesDatabaseService)
        {
            _casesDatabaseService = casesDatabaseService;
        }

        public int GetCount(CaseId caseId)
        {
            var index = FindIndex(caseId);

            return index >= 0 ? _items[index].Count : 0;
        }

        public void Add(CaseId caseId, int count)
        {
            AddItem(caseId, count);

            Changed?.Invoke();
        }

        public bool TrySpend(CaseId caseId, int count)
        {
            var index = FindIndex(caseId);

            if (index < 0 || _items[index].Count < count)
            {
                return false;
            }

            var remainingCount = _items[index].Count - count;

            if (remainingCount == 0)
            {
                _items.RemoveAt(index);
            }
            else
            {
                _items[index] = new FreeCaseOpenings(caseId, remainingCount);
            }

            Changed?.Invoke();

            return true;
        }

        public IReadOnlyList<FreeCaseOpeningsRecord> CreateRecords()
        {
            return _items
                .Select(item => new FreeCaseOpeningsRecord(item.CaseId, item.Count, _casesDatabaseService.GetCaseById(item.CaseId).Price))
                .ToList();
        }

        public void Restore(IReadOnlyList<FreeCaseOpeningsRecord> records)
        {
            _items.Clear();

            foreach (var record in records)
            {
                if (record.Count <= 0)
                {
                    continue;
                }

                AddItem(GetExistingCaseId(record), record.Count);
            }

            Changed?.Invoke();
        }

        public void Reset()
        {
            _items.Clear();

            Changed?.Invoke();
        }

        private CaseId GetExistingCaseId(FreeCaseOpeningsRecord record)
        {
            if (_casesDatabaseService.TryGetCaseById(record.CaseId, out _) == true)
            {
                return record.CaseId;
            }

            return _casesDatabaseService.GetClosestByPrice(record.Price).Id;
        }

        private void AddItem(CaseId caseId, int count)
        {
            var index = FindIndex(caseId);

            if (index < 0)
            {
                _items.Add(new FreeCaseOpenings(caseId, count));

                return;
            }

            _items[index] = new FreeCaseOpenings(caseId, _items[index].Count + count);
        }

        private int FindIndex(CaseId caseId)
        {
            return _items.FindIndex(item => item.CaseId == caseId);
        }
    }
}
