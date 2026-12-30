namespace Features.Cases.Data
{
    public readonly struct FreeCaseOpenings
    {
        public CaseId CaseId { get; }

        public int Count { get; }

        public FreeCaseOpenings(CaseId caseId, int count)
        {
            CaseId = caseId;
            Count = count;
        }
    }
}
