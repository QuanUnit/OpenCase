using NUnit.Framework;
using Shared.UI.Layout;
using Shared.UI.Layout.Orientation;
using UnityEditor;
using UnityEngine;

namespace Features.Contracts.Tests.EditMode
{
    public class ContractPortraitLayoutTests
    {
        private const string PrefabPath = "Assets/Game/Features/Contracts/Content/Prefabs/ContractSubPanel.prefab";

        [Test]
        public void Prefab_PortraitFittedGrids_DoNotHoldMinimumWidth()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            var fitters = prefab.GetComponentsInChildren<GridColumnsFitter>(true);

            Assert.AreEqual(3, fitters.Length);

            foreach (var fitter in fitters)
            {
                var element = fitter.GetComponent<OrientationLayoutElement>();

                Assert.IsNotNull(element, fitter.name);
                Assert.AreEqual(0f, new SerializedObject(element).FindProperty("_portrait.MinSize").vector2Value.x, fitter.name);
            }
        }

        [Test]
        public void Prefab_PortraitSummary_GivesFreeWidthToOutcome()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            var total = prefab.transform.Find("Content/ContractColumn/OutcomesPanel/Summary/Total");
            var element = total.GetComponent<OrientationLayoutElement>();

            Assert.AreEqual(0f, new SerializedObject(element).FindProperty("_portrait.FlexibleSize").vector2Value.x);
        }
    }
}
