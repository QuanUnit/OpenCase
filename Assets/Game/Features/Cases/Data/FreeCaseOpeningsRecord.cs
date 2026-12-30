namespace Features.Cases.Data
{
    public readonly struct FreeCaseOpeningsRecord
    {
        public CaseId CaseId { get; }

        public int Count { get; }

        public float Price { get; }

        public FreeCaseOpeningsRecord(CaseId caseId, int count, float price)
        {
            CaseId = caseId;
            Count = count;
            Price = price;
        }
    }
}
