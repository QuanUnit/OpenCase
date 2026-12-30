using UnityEngine;

namespace Features.Cases.Data
{
    public static class CaseSpinOffers
    {
        public static CaseSpinOffer Create(int freeCount, int selectedCount, int minCount, int maxCount)
        {
            var isFree = freeCount >= minCount;
            var availableCount = isFree == true ? Mathf.Min(freeCount, maxCount) : maxCount;

            return new CaseSpinOffer(isFree, Mathf.Clamp(selectedCount, minCount, availableCount), availableCount);
        }
    }
}
