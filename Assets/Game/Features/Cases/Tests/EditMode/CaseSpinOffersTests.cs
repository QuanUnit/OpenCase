using Features.Cases.Data;
using NUnit.Framework;

namespace Features.Cases.Tests.EditMode
{
    public class CaseSpinOffersTests
    {
        private const int MinCount = 1;
        private const int MaxCount = 5;

        [TestCase(0, 5, false, 5, 5)]
        [TestCase(2, 5, true, 2, 2)]
        [TestCase(7, 5, true, 5, 5)]
        [TestCase(7, 3, true, 3, 5)]
        [TestCase(1, 1, true, 1, 1)]
        public void Create_ReturnsOffer(int freeCount, int selectedCount, bool isFree, int count, int maxCount)
        {
            var offer = CaseSpinOffers.Create(freeCount, selectedCount, MinCount, MaxCount);

            Assert.AreEqual(isFree, offer.IsFree);
            Assert.AreEqual(count, offer.Count);
            Assert.AreEqual(maxCount, offer.MaxCount);
        }
    }
}
