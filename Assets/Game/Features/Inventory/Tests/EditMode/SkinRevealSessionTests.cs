using System.Collections.Generic;
using Features.Inventory.Data;
using Features.Skins.Data;
using NUnit.Framework;
using Shared.Economy;
using Shared.Identifiers;

namespace Features.Inventory.Tests.EditMode
{
    public class SkinRevealSessionTests
    {
        private List<Skin> CreateSkins(int count)
        {
            var skins = new List<Skin>();

            for (var index = 0; index < count; index++)
            {
                skins.Add(CreateSkin((index + 1) * 100));
            }

            return skins;
        }

        private SkinRevealSession CreateSession(IReadOnlyList<Skin> skins)
        {
            var prices = new List<Money>();

            foreach (var skin in skins)
            {
                prices.Add(skin.Price);
            }

            return new SkinRevealSession(skins, prices);
        }

        private Skin CreateSkin(long cents)
        {
            return new Skin(EntityIds.CreateUnique<SkinId>("TestSkin"), EntityIds.CreateUnique<SkinInstanceId>(SkinInstanceId.EntityName), 0.1f, new Money(cents), false, false);
        }

        [Test]
        public void Constructor_Skins_AllUnsoldWithZeroSoldTotal()
        {
            var skins = CreateSkins(3);

            var session = CreateSession(skins);

            Assert.AreEqual(3, session.Count);
            Assert.AreEqual(new List<int>() { 0, 1, 2 }, session.GetUnsoldIndices());
            Assert.AreEqual(skins, session.GetUnsoldSkins());
            Assert.AreEqual(default(Money), session.SoldTotal);
        }

        [Test]
        public void MarkSold_OneSkin_ExcludedFromUnsoldAndAddedToSoldTotal()
        {
            var skins = CreateSkins(3);
            var session = CreateSession(skins);

            session.MarkSold(1, new Money(250));

            Assert.IsTrue(session.IsSold(1) == true);
            Assert.IsTrue(session.IsSold(0) == false);
            Assert.AreEqual(new List<int>() { 0, 2 }, session.GetUnsoldIndices());
            Assert.AreEqual(new List<Skin>() { skins[0], skins[2] }, session.GetUnsoldSkins());
            Assert.AreEqual(new Money(250), session.SoldTotal);
        }

        [Test]
        public void MarkSold_PartialThenRest_SoldTotalCoversEverySale()
        {
            var session = CreateSession(CreateSkins(5));

            session.MarkSold(1, new Money(273));

            foreach (var index in session.GetUnsoldIndices())
            {
                session.MarkSold(index, new Money(1 + index * 10));
            }

            Assert.AreEqual(0, session.GetUnsoldIndices().Count);
            Assert.AreEqual(new Money(367), session.SoldTotal);
        }

        [Test]
        public void MarkSold_ZeroAmount_CountsAsSoldButNotInTotal()
        {
            var session = CreateSession(CreateSkins(2));

            session.MarkSold(0, default(Money));

            Assert.IsTrue(session.IsSold(0) == true);
            Assert.AreEqual(new List<int>() { 1 }, session.GetUnsoldIndices());
            Assert.AreEqual(default(Money), session.SoldTotal);
        }

        [Test]
        public void GetSkin_Index_ReturnsSameInstance()
        {
            var skins = CreateSkins(4);

            var session = CreateSession(skins);

            Assert.AreSame(skins[3], session.GetSkin(3));
        }

        [Test]
        public void GetBestIndex_ReturnsMaxPrice()
        {
            var skins = new List<Skin>() { CreateSkin(100), CreateSkin(900), CreateSkin(300) };

            var session = CreateSession(skins);

            Assert.AreEqual(1, session.GetBestIndex());
        }

        [Test]
        public void GetBestIndex_SellPriceDiffersFromSkinPrice_UsesSellPrice()
        {
            var skins = new List<Skin>() { CreateSkin(900), CreateSkin(300) };
            var sellPrices = new List<Money>() { new Money(50), new Money(200) };

            var session = new SkinRevealSession(skins, sellPrices);

            Assert.AreEqual(1, session.GetBestIndex());
        }

        [Test]
        public void GetBestIndex_Tie_ReturnsFirst()
        {
            var skins = new List<Skin>() { CreateSkin(100), CreateSkin(500), CreateSkin(500) };

            var session = CreateSession(skins);

            Assert.AreEqual(1, session.GetBestIndex());
        }

        [Test]
        public void GetBestIndex_SingleSkin_ReturnsZero()
        {
            var session = CreateSession(CreateSkins(1));

            Assert.AreEqual(0, session.GetBestIndex());
        }
    }
}
