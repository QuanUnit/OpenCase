using System.Linq;
using NUnit.Framework;
using Shared.Editor.UI;
using UnityEditor;

namespace Shared.Editor.Tests.EditMode
{
    public class SlicedImagesTests
    {
        private const string PrefabsSearchRoot = "Assets/Game";

        [Test]
        public void AllUiPrefabs_HaveNoDistortedSlicedImages()
        {
            var prefabPaths = AssetDatabase.FindAssets("t:Prefab", new[] { PrefabsSearchRoot })
                .Select(AssetDatabase.GUIDToAssetPath)
                .ToList();

            var violations = SlicedImagesValidator.FindViolations(prefabPaths);

            Assert.IsEmpty(violations, string.Join("\n", violations));
        }
    }
}
