using System;
using System.Collections.Generic;
using Features.Cases.Data;
using Features.Cases.Services;

namespace Features.Levels.Tests.EditMode
{
    public class FakeFreeCaseOpeningsService : IFreeCaseOpeningsService
    {
        public event Action Changed;

        public List<FreeCaseOpenings> Added { get; } = new List<FreeCaseOpenings>();

        public int ResetCalls { get; private set; }

        public IReadOnlyList<FreeCaseOpenings> Items => Added;

        public int TotalCount => Added.Count;

        public int GetCount(CaseId caseId)
        {
            return 0;
        }

        public void Add(CaseId caseId, int count)
        {
            Added.Add(new FreeCaseOpenings(caseId, count));

            Changed?.Invoke();
        }

        public bool TrySpend(CaseId caseId, int count)
        {
            return false;
        }

        public IReadOnlyList<FreeCaseOpeningsRecord> CreateRecords()
        {
            return new List<FreeCaseOpeningsRecord>();
        }

        public void Restore(IReadOnlyList<FreeCaseOpeningsRecord> records)
        {
        }

        public void Reset()
        {
            ResetCalls++;
        }
    }
}
