using System.Collections.Generic;
using System.Linq;
using Features.Showcase.Configs;
using Features.Showcase.UI.Panels;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Features.Showcase.Tests.EditMode
{
    public class ShowcaseContentTests
    {
        private const string ConfigPath = "Assets/Game/Features/Showcase/Content/Configs/ShowcaseConfig.asset";
        private const string PanelPath = "Assets/Game/Features/Showcase/Content/Prefabs/ShowcaseSubPanel.prefab";

        private ShowcaseConfig _config;

        [SetUp]
        public void SetUp()
        {
            _config = AssetDatabase.LoadAssetAtPath<ShowcaseConfig>(ConfigPath);
        }

        [Test]
        public void Config_SlotsCount_IsTwenty()
        {
            Assert.AreEqual(20, _config.StartSlotsCount + _config.SlotPrices.Count);
        }

        [Test]
        public void Config_SlotPrices_Ascending()
        {
            AssertAscending(_config.SlotPrices.Select(price => price.Cents).ToList());
        }

        [Test]
        public void Config_BankCapacities_Ascending()
        {
            AssertAscending(_config.BankLevels.Select(level => level.Capacity.Cents).ToList());
        }

        [Test]
        public void Config_BankUpgradeCosts_Ascending()
        {
            AssertAscending(_config.BankLevels.Select(level => level.UpgradeCost.Cents).ToList());
        }

        [Test]
        public void Config_Income_GrowsSlowerThanPrice()
        {
            Assert.Greater(_config.IncomeFactor, 0f);
            Assert.Greater(_config.IncomePriceExponent, 0f);
            Assert.Less(_config.IncomePriceExponent, 1f);
        }

        [Test]
        public void BankPopup_LevelViews_MatchConfigLevels()
        {
            var panel = AssetDatabase.LoadAssetAtPath<GameObject>(PanelPath);
            var popup = panel.GetComponentInChildren<ShowcaseBankPopup>(true);
            var views = new SerializedObject(popup).FindProperty("_levels");

            Assert.AreEqual(10, _config.BankLevels.Count);
            Assert.AreEqual(_config.BankLevels.Count, views.arraySize);

            for (var index = 0; index < views.arraySize; index++)
            {
                Assert.AreEqual($"Level{index + 1}", views.GetArrayElementAtIndex(index).objectReferenceValue.name);
            }
        }

        private void AssertAscending(IReadOnlyList<long> values)
        {
            Assert.That(values, Is.Ordered.Ascending);
            Assert.That(values, Is.Unique);
        }
    }
}
