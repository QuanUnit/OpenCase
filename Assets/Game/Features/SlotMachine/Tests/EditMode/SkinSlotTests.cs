using System.Collections.Generic;
using System.Linq;
using Features.Skins.Configs;
using Features.SlotMachine.Data;
using Features.SlotMachine.UI;
using NUnit.Framework;
using Shared.UI.Effects;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Features.SlotMachine.Tests.EditMode
{
    public class SkinSlotTests
    {
        private const string PrefabPath = "Assets/Game/Features/SlotMachine/Content/Prefabs/SkinSlot.prefab";
        private const string ContentPath = "Visual/Info/Content";
        private const string PriceRowPath = ContentPath + "/PriceRow";
        private const string SellPath = PriceRowPath + "/SellButton";
        private const float SoldPrice = 12.34f;
        private const float MinTouchHeight = 81f;
        private const float MinTextSize = 17f;
        private const float NarrowestPhoneWidth = 694f;

        private GameObject _canvas;
        private SkinSlot _slot;

        [SetUp]
        public void SetUp()
        {
            _canvas = new GameObject("Canvas", typeof(Canvas));
            _slot = Object.Instantiate(AssetDatabase.LoadAssetAtPath<SkinSlot>(PrefabPath), _canvas.transform);
            _slot.ResetState();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_canvas);
        }

        [Test]
        public void ApplyRevealSize_SoldSlot_KeepsSoldAndPrice()
        {
            var price = Find<NumberCounter>(PriceRowPath + "/Price");
            _slot.ApplyRevealSize(GetSize(SlotRevealMode.Landscape));
            price.SetValueImmediately(SoldPrice);
            _slot.SetSold();
            var priceText = price.GetComponent<TMP_Text>().text;

            _slot.ApplyRevealSize(GetSize(SlotRevealMode.PortraitRow));
            _slot.ApplyRevealSize(GetSize(SlotRevealMode.PortraitSingle));
            _slot.ApplyRevealSize(GetSize(SlotRevealMode.Landscape));

            Assert.That(Find<TMP_Text>(SellPath + "/Visual/Label").text, Is.EqualTo("SOLD"));
            Assert.That(Find<CanvasGroup>(SellPath).blocksRaycasts, Is.False);
            Assert.That(price.Value, Is.EqualTo(SoldPrice));
            Assert.That(price.GetComponent<TMP_Text>().text, Is.EqualTo(priceText));
        }

        [TestCase(SlotRevealMode.PortraitSingle, 1.259f)]
        [TestCase(SlotRevealMode.PortraitRow, 1.14f)]
        [TestCase(SlotRevealMode.PortraitRow, 0.732f)]
        [TestCase(SlotRevealMode.PortraitRow, 0.5386f)]
        public void ApplyRevealSize_PortraitScale_SellTouchAndTextsReachMinimum(SlotRevealMode mode, float reelScale)
        {
            _slot.transform.localScale = new Vector3(reelScale, reelScale, 1f);

            _slot.ApplyRevealSize(GetSize(mode));

            var screenScale = Find<RectTransform>(ContentPath).localScale.y * reelScale;
            var touchHeight = Find<LayoutElement>(SellPath).preferredHeight - Find<Image>(SellPath).raycastPadding.y - Find<Image>(SellPath).raycastPadding.w;

            Assert.That(touchHeight * screenScale, Is.GreaterThanOrEqualTo(MinTouchHeight - 0.01f));
            Assert.That(Find<TMP_Text>(ContentPath + "/TextColumn/Weapon").fontSizeMin * screenScale, Is.GreaterThanOrEqualTo(MinTextSize - 0.01f));
            Assert.That(Find<TMP_Text>(ContentPath + "/TextColumn/Name").fontSizeMin * screenScale, Is.GreaterThanOrEqualTo(MinTextSize - 0.01f));
            Assert.That(Find<TMP_Text>(PriceRowPath + "/Price").fontSizeMin * screenScale, Is.GreaterThanOrEqualTo(MinTextSize - 0.01f));
        }

        [TestCase(1.141f)]
        [TestCase(1.009f)]
        [TestCase(0.855f)]
        [TestCase(0.732f)]
        public void ApplyRevealSize_RowOnNarrowestPhone_EveryWeaponNameFits(float reelScale)
        {
            var maxWidth = NarrowestPhoneWidth / reelScale - 16f;
            _slot.transform.localScale = new Vector3(reelScale, reelScale, 1f);
            ((RectTransform)_slot.transform).sizeDelta = new Vector2(maxWidth, 220f);
            Find<RectTransform>("Visual/Info").gameObject.SetActive(true);

            _slot.ApplyRevealSize(SlotRevealLayout.Calculate(new Vector2(268f, 220f), 1.18f, 340f, maxWidth, SlotRevealMode.PortraitRow));
            LayoutRebuilder.ForceRebuildLayoutImmediate(Find<RectTransform>(ContentPath));

            var weapon = Find<TMP_Text>(ContentPath + "/TextColumn/Weapon");
            var availableWidth = weapon.rectTransform.rect.width;
            weapon.enableAutoSizing = false;
            weapon.fontSize = weapon.fontSizeMin;

            foreach (var weaponName in GetWeaponNames())
            {
                Assert.That(weapon.GetPreferredValues(weaponName).x, Is.LessThanOrEqualTo(availableWidth), weaponName);
            }
        }

        [Test]
        public void ResetState_AfterPortraitReveal_RestoresLandscapeInfo()
        {
            _slot.ApplyRevealSize(GetSize(SlotRevealMode.PortraitRow));

            _slot.ResetState();

            Assert.That(Find<LayoutElement>(SellPath).preferredHeight, Is.EqualTo(56f));
            Assert.That(Find<Image>(SellPath).raycastPadding, Is.EqualTo(Vector4.zero));
            Assert.That(Find<TMP_Text>(ContentPath + "/TextColumn/Name").enableAutoSizing, Is.False);
            Assert.That(Find<TMP_Text>(ContentPath + "/TextColumn/Name").fontSize, Is.EqualTo(32f));
        }

        private IEnumerable<string> GetWeaponNames()
        {
            return AssetDatabase.FindAssets($"t:{nameof(SkinConfig)}")
                .Select(guid => AssetDatabase.LoadAssetAtPath<SkinConfig>(AssetDatabase.GUIDToAssetPath(guid)).WeaponName)
                .Distinct();
        }

        private SlotRevealSize GetSize(SlotRevealMode mode)
        {
            return SlotRevealLayout.Calculate(new Vector2(268f, 220f), 1.18f, 340f, 700f, mode);
        }

        private T Find<T>(string path) where T : Component
        {
            return _slot.transform.Find(path).GetComponent<T>();
        }
    }
}
