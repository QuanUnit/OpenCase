using Features.Inventory.UI.Panels;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Inventory.Tests.EditMode
{
    public class SkinRevealSlotTests
    {
        private const string PrefabPath = "Assets/Game/Features/Inventory/Content/Prefabs/SkinRevealSlot.prefab";

        private GameObject _instance;

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_instance);
        }

        [Test]
        public void SetScale_ChangesSizes_KeepsSoldAndAppearState()
        {
            _instance = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath));
            var slot = _instance.GetComponent<SkinRevealSlot>();
            var serialized = new SerializedObject(slot);
            var scaler = (RectTransform)serialized.FindProperty("_scaler").objectReferenceValue;
            var cardArea = (LayoutElement)serialized.FindProperty("_cardArea").objectReferenceValue;
            var appearGroup = (CanvasGroup)serialized.FindProperty("_appearGroup").objectReferenceValue;
            var appearRoot = (RectTransform)serialized.FindProperty("_appearRoot").objectReferenceValue;
            var sellGroup = (CanvasGroup)serialized.FindProperty("_sellGroup").objectReferenceValue;
            var sellButton = (Button)serialized.FindProperty("_sellButton").objectReferenceValue;
            appearGroup.alpha = 0.3f;
            appearRoot.localScale = new Vector3(0.9f, 0.9f, 1f);
            sellGroup.blocksRaycasts = false;
            sellButton.interactable = false;

            slot.SetScale(1.3f);

            Assert.AreEqual(new Vector3(1.3f, 1.3f, 1f), scaler.localScale);
            Assert.AreEqual(520f, cardArea.preferredWidth, 0.001f);
            Assert.AreEqual(702f, cardArea.preferredHeight, 0.001f);
            Assert.AreEqual(0.3f, appearGroup.alpha, 0.001f);
            Assert.AreEqual(0.9f, appearRoot.localScale.x, 0.001f);
            Assert.IsFalse(sellGroup.blocksRaycasts);
            Assert.IsFalse(sellButton.interactable);
        }
    }
}
