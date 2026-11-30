using System;
using System.Collections.Generic;
using NUnit.Framework;
using QCore.Tools.Collections;
using Shared.Tools.Random;

namespace Shared.Tests.EditMode
{
    public class RandomSourceExtensionsTests
    {
        private WeightedMap<string> CreateMap()
        {
            var map = new WeightedMap<string>();
            map.Add("first", 1f);
            map.Add("second", 3f);

            return map;
        }

        [Test]
        public void GetRandom_ValueAtWeightBoundary_ReturnsMatchingEntry()
        {
            var map = CreateMap();
            var random = new FakeRandomSource();

            random.Enqueue(0.2f);
            random.Enqueue(0.3f);

            Assert.AreEqual("first", map.GetRandom(random));
            Assert.AreEqual("second", map.GetRandom(random));
        }

        [Test]
        public void GetRandom_EmptyMap_Throws()
        {
            var map = new WeightedMap<string>();
            var random = new FakeRandomSource();

            Assert.Throws<InvalidOperationException>(() => map.GetRandom(random));
        }

        [Test]
        public void GetRandom_ValueNearOne_ReturnsLastEntry()
        {
            var map = CreateMap();
            var random = new FakeRandomSource { DefaultValue = 0.99999f };

            Assert.AreEqual("second", map.GetRandom(random));
        }

        [Test]
        public void GetRandom_List_ReturnsElementAtRandomIndex()
        {
            IReadOnlyList<int> list = new List<int> { 5, 6, 7 };
            var random = new FakeRandomSource();

            Assert.AreEqual(5, list.GetRandom(random));
        }

        [Test]
        public void Shuffle_List_KeepsSameElements()
        {
            var list = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };

            list.Shuffle(new UnityRandomSource());

            CollectionAssert.AreEquivalent(new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 }, list);
        }

        [Test]
        public void Shuffle_FakeRandom_PicksSwapIndexFromRandom()
        {
            var list = new List<int> { 1, 2, 3 };

            list.Shuffle(new FakeRandomSource());

            CollectionAssert.AreEqual(new List<int> { 2, 3, 1 }, list);
        }

        [Test]
        public void Roll_ValueBelowChance_ReturnsTrue()
        {
            var random = new FakeRandomSource { DefaultValue = 0.4f };

            Assert.IsTrue(random.Roll(0.5f) == true);
            Assert.IsTrue(random.Roll(0.4f) == false);
        }
    }
}
