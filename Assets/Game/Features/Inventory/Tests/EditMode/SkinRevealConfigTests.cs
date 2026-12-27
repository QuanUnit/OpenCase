using Features.Inventory.Configs;
using NUnit.Framework;
using Shared.UI.Layout.Orientation;
using UnityEditor;

namespace Features.Inventory.Tests.EditMode
{
    public class SkinRevealConfigTests
    {
        private const string ConfigPath = "Assets/Game/Features/Inventory/Content/Configs/SkinRevealConfig.asset";

        [TestCase(1, 1f)]
        [TestCase(2, 1f)]
        [TestCase(3, 1f)]
        [TestCase(4, 0.9f)]
        [TestCase(5, 0.85f)]
        public void GetCardScale_Landscape_ReturnsTableValue(int count, float expected)
        {
            var config = AssetDatabase.LoadAssetAtPath<SkinRevealConfig>(ConfigPath);

            Assert.AreEqual(expected, config.GetCardScale(count, LayoutOrientation.Landscape));
        }

        [TestCase(1)]
        [TestCase(5)]
        public void GetCardScale_Portrait_ReturnsPortraitScale(int count)
        {
            var config = AssetDatabase.LoadAssetAtPath<SkinRevealConfig>(ConfigPath);

            Assert.AreEqual(1.3f, config.GetCardScale(count, LayoutOrientation.Portrait));
        }
    }
}
