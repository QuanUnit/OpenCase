using System.Collections.Generic;
using System.Linq;
using Features.Inventory.Data;
using Features.Skins.Data;
using NUnit.Framework;
using Shared.Economy;
using Shared.Identifiers;

namespace Features.Inventory.Tests.EditMode
{
    public class SkinPickerModelTests
    {
        private SkinPickerEntry CreateEntry(Rarity rarity, float price, bool isStatTrak = false, bool isSouvenir = false)
        {
            var skin = new Skin(EntityIds.CreateUnique<SkinId>("TestSkin"), EntityIds.CreateUnique<SkinInstanceId>(SkinInstanceId.EntityName), 0.1f, MoneyMath.FromUnits(price), isStatTrak, isSouvenir);

            return new SkinPickerEntry(skin, rarity, skin.Price);
        }

        private List<SkinPickerEntry> CreateEntries(int count)
        {
            var entries = new List<SkinPickerEntry>();

            for (var index = 0; index < count; index++)
            {
                entries.Add(CreateEntry(Rarity.MilSpec, count - index));
            }

            return entries;
        }

        private SkinPickerModel CreateModel(IReadOnlyList<SkinPickerEntry> entries, int pageSize = 100)
        {
            var model = new SkinPickerModel();

            model.SetPageSize(pageSize);
            model.SetEntries(entries);

            return model;
        }

        [Test]
        public void Default_SortsByRarityDescendingThenPriceDescending()
        {
            var covertCheap = CreateEntry(Rarity.Covert, 1f);
            var covertExpensive = CreateEntry(Rarity.Covert, 5f);
            var milSpec = CreateEntry(Rarity.MilSpec, 10f);

            var model = CreateModel(new[] { covertCheap, milSpec, covertExpensive });

            CollectionAssert.AreEqual(new[] { covertExpensive.Skin, covertCheap.Skin, milSpec.Skin }, model.Filtered.Select(entry => entry.Skin));
        }

        [Test]
        public void SetSort_RarityAscending_SortsLowRarityFirst()
        {
            var covertCheap = CreateEntry(Rarity.Covert, 1f);
            var covertExpensive = CreateEntry(Rarity.Covert, 5f);
            var milSpec = CreateEntry(Rarity.MilSpec, 10f);
            var model = CreateModel(new[] { covertCheap, milSpec, covertExpensive });

            model.SetSort(SkinPickerSortField.Rarity, false);

            Assert.IsTrue(model.IsDescending == false);
            CollectionAssert.AreEqual(new[] { milSpec.Skin, covertCheap.Skin, covertExpensive.Skin }, model.Filtered.Select(entry => entry.Skin));
        }

        [Test]
        public void SetSort_Price_SortsByPriceDescending()
        {
            var covertCheap = CreateEntry(Rarity.Covert, 1f);
            var covertExpensive = CreateEntry(Rarity.Covert, 5f);
            var milSpec = CreateEntry(Rarity.MilSpec, 10f);
            var model = CreateModel(new[] { covertCheap, milSpec, covertExpensive });

            model.SetSort(SkinPickerSortField.Price, true);

            Assert.AreEqual(SkinPickerSortField.Price, model.SortField);
            Assert.IsTrue(model.IsDescending == true);
            CollectionAssert.AreEqual(new[] { milSpec.Skin, covertExpensive.Skin, covertCheap.Skin }, model.Filtered.Select(entry => entry.Skin));
        }

        [Test]
        public void SetSort_PriceAscending_SortsCheapFirst()
        {
            var covertCheap = CreateEntry(Rarity.Covert, 1f);
            var covertExpensive = CreateEntry(Rarity.Covert, 5f);
            var milSpec = CreateEntry(Rarity.MilSpec, 10f);
            var model = CreateModel(new[] { covertCheap, milSpec, covertExpensive });

            model.SetSort(SkinPickerSortField.Price, false);

            CollectionAssert.AreEqual(new[] { covertCheap.Skin, covertExpensive.Skin, milSpec.Skin }, model.Filtered.Select(entry => entry.Skin));
        }

        [Test]
        public void ToggleRarity_TwoRarities_ShowsBoth()
        {
            var covert = CreateEntry(Rarity.Covert, 1f);
            var milSpec = CreateEntry(Rarity.MilSpec, 1f);
            var restricted = CreateEntry(Rarity.Restricted, 1f);
            var model = CreateModel(new[] { covert, milSpec, restricted });

            model.ToggleRarity(Rarity.Covert);
            model.ToggleRarity(Rarity.MilSpec);

            CollectionAssert.AreEquivalent(new[] { covert.Skin, milSpec.Skin }, model.Filtered.Select(entry => entry.Skin));
        }

        [Test]
        public void ToggleRarity_Twice_RemovesRarity()
        {
            var model = CreateModel(new[] { CreateEntry(Rarity.Covert, 1f), CreateEntry(Rarity.MilSpec, 1f) });

            model.ToggleRarity(Rarity.Covert);
            model.ToggleRarity(Rarity.Covert);

            Assert.AreEqual(0, model.RarityFilter.Count);
            Assert.AreEqual(2, model.Filtered.Count);
        }

        [Test]
        public void ClearRarityFilter_ShowsAll()
        {
            var model = CreateModel(new[] { CreateEntry(Rarity.Covert, 1f), CreateEntry(Rarity.MilSpec, 1f) });
            model.ToggleRarity(Rarity.Covert);

            model.ClearRarityFilter();

            Assert.AreEqual(2, model.Filtered.Count);
        }

        [Test]
        public void SetStatTrakOnly_True_ShowsOnlyStatTrak()
        {
            var statTrak = CreateEntry(Rarity.Covert, 1f, isStatTrak: true);
            var model = CreateModel(new[] { statTrak, CreateEntry(Rarity.Covert, 1f), CreateEntry(Rarity.Covert, 1f, isSouvenir: true) });

            model.SetStatTrakOnly(true);

            CollectionAssert.AreEqual(new[] { statTrak.Skin }, model.Filtered.Select(entry => entry.Skin));
        }

        [Test]
        public void SetSouvenirOnly_True_ShowsOnlySouvenir()
        {
            var souvenir = CreateEntry(Rarity.Covert, 1f, isSouvenir: true);
            var model = CreateModel(new[] { souvenir, CreateEntry(Rarity.Covert, 1f), CreateEntry(Rarity.Covert, 1f, isStatTrak: true) });

            model.SetSouvenirOnly(true);

            CollectionAssert.AreEqual(new[] { souvenir.Skin }, model.Filtered.Select(entry => entry.Skin));
        }

        [Test]
        public void BothFlags_ShowsOnlyEntriesWithBoth()
        {
            var both = CreateEntry(Rarity.Covert, 1f, isStatTrak: true, isSouvenir: true);
            var model = CreateModel(new[] { both, CreateEntry(Rarity.Covert, 1f, isStatTrak: true), CreateEntry(Rarity.Covert, 1f, isSouvenir: true) });

            model.SetStatTrakOnly(true);
            model.SetSouvenirOnly(true);

            CollectionAssert.AreEqual(new[] { both.Skin }, model.Filtered.Select(entry => entry.Skin));
        }

        [Test]
        public void Paging_SevenEntriesPageSizeThree_ThreePages()
        {
            var model = CreateModel(CreateEntries(7), 3);

            Assert.AreEqual(3, model.PagesCount);
            Assert.AreEqual(3, model.CurrentPage.Count);

            model.PreviousPage();
            Assert.AreEqual(0, model.PageIndex);

            model.NextPage();
            model.NextPage();
            Assert.AreEqual(2, model.PageIndex);
            Assert.AreEqual(1, model.CurrentPage.Count);

            model.NextPage();
            Assert.AreEqual(2, model.PageIndex);
        }

        [Test]
        public void Filter_NothingMatches_PagesCountIsOneAndPageEmpty()
        {
            var model = CreateModel(CreateEntries(5), 3);

            model.ToggleRarity(Rarity.Covert);

            Assert.AreEqual(1, model.PagesCount);
            Assert.AreEqual(0, model.PageIndex);
            Assert.AreEqual(0, model.CurrentPage.Count);
            Assert.AreEqual(5, model.TotalCount);
        }

        [Test]
        public void FilterChange_ResetsPageToFirst()
        {
            var model = CreateModel(CreateEntries(7), 3);
            model.NextPage();

            model.SetStatTrakOnly(false);
            model.SetSort(SkinPickerSortField.Price, true);

            Assert.AreEqual(0, model.PageIndex);
        }

        [Test]
        public void SetEntries_CurrentPageGone_ClampsToLastPage()
        {
            var entries = CreateEntries(7);
            var model = CreateModel(entries, 3);
            model.NextPage();
            model.NextPage();

            model.SetEntries(entries.Take(6).ToList());

            Assert.AreEqual(1, model.PageIndex);
            Assert.AreEqual(3, model.CurrentPage.Count);
        }

        [Test]
        public void SetEntries_NewEntry_KeepsPageIndex()
        {
            var entries = CreateEntries(7);
            var model = CreateModel(entries, 3);
            model.NextPage();

            entries.Add(CreateEntry(Rarity.Covert, 100f));
            model.SetEntries(entries);

            Assert.AreEqual(1, model.PageIndex);
        }

        [Test]
        public void SetPageSize_Shrinks_KeepsFirstEntryVisible()
        {
            var model = CreateModel(CreateEntries(10), 4);
            model.NextPage();
            model.NextPage();
            var first = model.CurrentPage[0].Skin;

            model.SetPageSize(3);

            Assert.AreEqual(2, model.PageIndex);
            Assert.IsTrue(model.CurrentPage.Any(entry => entry.Skin == first) == true);
        }

        [Test]
        public void SetPageSize_ShrinkThenRestore_ReturnsToOriginalPage()
        {
            var model = CreateModel(CreateEntries(70), 14);
            model.NextPage();
            model.NextPage();

            model.SetPageSize(6);
            model.SetPageSize(14);

            Assert.AreEqual(2, model.PageIndex);
        }

        [TestCase(16, 9)]
        [TestCase(9, 16)]
        public void SetPageSize_RotationThereAndBack_KeepsFirstEntryVisible(int rotatedSize, int initialSize)
        {
            var model = CreateModel(CreateEntries(40), initialSize);
            model.NextPage();
            var first = model.CurrentPage[0].Skin;

            model.SetPageSize(rotatedSize);

            Assert.IsTrue(model.CurrentPage.Any(entry => entry.Skin == first) == true);

            model.SetPageSize(initialSize);

            Assert.AreEqual(1, model.PageIndex);
            Assert.AreEqual(first, model.CurrentPage[0].Skin);
        }

        [Test]
        public void SetPageSize_Zero_TreatedAsOne()
        {
            var model = CreateModel(CreateEntries(3), 0);

            Assert.AreEqual(1, model.PageSize);
            Assert.AreEqual(3, model.PagesCount);
        }

        [Test]
        public void ApplyAutoRarity_ReplacesUserRarities()
        {
            var model = CreateModel(CreateEntries(3));
            model.ToggleRarity(Rarity.MilSpec);
            model.ToggleRarity(Rarity.Covert);

            model.ApplyAutoRarity(Rarity.Restricted);

            CollectionAssert.AreEquivalent(new[] { Rarity.Restricted }, model.RarityFilter);
        }

        [Test]
        public void ReleaseAutoRarity_UserDidNotTouch_ClearsFilter()
        {
            var model = CreateModel(CreateEntries(3));
            model.ApplyAutoRarity(Rarity.Restricted);

            model.ReleaseAutoRarity();

            Assert.AreEqual(0, model.RarityFilter.Count);
        }

        [Test]
        public void ReleaseAutoRarity_UserChangedRarity_KeepsFilter()
        {
            var model = CreateModel(CreateEntries(3));
            model.ApplyAutoRarity(Rarity.Restricted);
            model.ToggleRarity(Rarity.Classified);

            model.ReleaseAutoRarity();

            CollectionAssert.AreEquivalent(new[] { Rarity.Restricted, Rarity.Classified }, model.RarityFilter);
        }

        [Test]
        public void ReleaseAutoRarity_UserChangedSortOrStatTrak_StillClears()
        {
            var model = CreateModel(CreateEntries(3));
            model.ApplyAutoRarity(Rarity.Restricted);
            model.SetSort(SkinPickerSortField.Price, false);
            model.SetStatTrakOnly(true);

            model.ReleaseAutoRarity();

            Assert.AreEqual(0, model.RarityFilter.Count);
        }

        [Test]
        public void ReleaseAutoRarity_WithoutApply_KeepsUserFilter()
        {
            var model = CreateModel(CreateEntries(3));
            model.ToggleRarity(Rarity.Covert);

            model.ReleaseAutoRarity();

            CollectionAssert.AreEquivalent(new[] { Rarity.Covert }, model.RarityFilter);
        }

        [Test]
        public void Changed_RaisedOnStateChange()
        {
            var model = CreateModel(CreateEntries(7), 3);
            var raisedCount = 0;
            model.Changed += () => raisedCount++;

            model.NextPage();
            model.ToggleRarity(Rarity.Covert);
            model.SetEntries(CreateEntries(2));

            Assert.AreEqual(3, raisedCount);
        }
    }
}
