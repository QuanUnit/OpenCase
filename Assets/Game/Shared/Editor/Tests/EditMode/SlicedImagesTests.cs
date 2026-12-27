using System.Linq;
using NUnit.Framework;
using Shared.Editor.UI;
using Shared.UI.Layout.Orientation;
using UnityEditor;

namespace Shared.Editor.Tests.EditMode
{
    public class SlicedImagesTests
    {
        private const string PrefabsSearchRoot = "Assets/Game";

        [Test]
        public void AllUiPrefabs_HaveNoDistortedSlicedImages([Values] LayoutOrientation orientation)
        {
            var prefabPaths = AssetDatabase.FindAssets("t:Prefab", new[] { PrefabsSearchRoot })
                .Select(AssetDatabase.GUIDToAssetPath)
                .ToList();

            var violations = SlicedImagesValidator.FindViolations(prefabPaths, orientation);

            Assert.IsEmpty(violations, string.Join("\n", violations));
        }
    }
}
