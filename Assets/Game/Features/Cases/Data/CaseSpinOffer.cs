namespace Features.Cases.Data
{
    public readonly struct CaseSpinOffer
    {
        public bool IsFree { get; }

        public int Count { get; }

        public int MaxCount { get; }

        public CaseSpinOffer(bool isFree, int count, int maxCount)
        {
            IsFree = isFree;
            Count = count;
            MaxCount = maxCount;
        }
    }
}
