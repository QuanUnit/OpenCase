using System;
using System.Collections.Generic;
using Features.Cases.Data;

namespace Features.Cases.Services
{
    public interface IFreeCaseOpeningsService
    {
        public event Action Changed;

        public IReadOnlyList<FreeCaseOpenings> Items { get; }

        public int TotalCount { get; }

        public int GetCount(CaseId caseId);

        public void Add(CaseId caseId, int count);

        public bool TrySpend(CaseId caseId, int count);

        public IReadOnlyList<FreeCaseOpeningsRecord> CreateRecords();

        public void Restore(IReadOnlyList<FreeCaseOpeningsRecord> records);

        public void Reset();
    }
}
