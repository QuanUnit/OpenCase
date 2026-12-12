using System.IO;
using Features.Cases.Configs;
using Shared.Editor.SpriteAtlases;
using Shared.Tools.Colors;
using UnityEditor;
using UnityEngine;

namespace Features.Cases.Editor.AccentColors
{
    public static class CaseAccentColorsFiller
    {
        private const string MenuPath = "Tools/Cases/Fill Accent Colors";
        private const int PlaceholderTextureSize = 2;

        [MenuItem(MenuPath)]
        public static void Fill()
        {
            var config = FindConfig();

            if (config == null)
            {
                Debug.LogError($"{nameof(CaseAccentColorsConfig)} asset not found");
                return;
            }

            var filledCount = 0;
            var fallbackCount = 0;
            var skippedCount = 0;

            foreach (var category in config.AllCases.CategoriesMap)
            {
                foreach (var caseConfig in category.Value)
                {
                    var result = FillCase(caseConfig, config);

                    if (result == FillResult.Skipped)
                    {
                        skippedCount++;
                        continue;
                    }

                    if (result == FillResult.Fallback)
                    {
                        fallbackCount++;
                    }

                    filledCount++;
                }
            }

            AssetDatabase.SaveAssets();
            Debug.Log($"Case accent colors: filled {filledCount}, fallback {fallbackCount}, skipped {skippedCount}");
        }

        public static void FillSingle(CaseConfig caseConfig)
        {
            var config = FindConfig();

            if (config == null)
            {
                Debug.LogError($"{nameof(CaseAccentColorsConfig)} asset not found");
                return;
            }

            FillCase(caseConfig, config);
        }

        private static FillResult FillCase(CaseConfig caseConfig, CaseAccentColorsConfig config)
        {
            var iconPath = AtlasedSpriteReferences.GetSpritePath(caseConfig.ContextData.SpriteSource);

            if (string.IsNullOrEmpty(iconPath) == true || File.Exists(iconPath) == false)
            {
                Debug.LogWarning($"Case '{caseConfig.name}' has no icon file, accent color skipped", caseConfig);
                return FillResult.Skipped;
            }

            var isFound = TryReadDominantColor(iconPath, config.Settings, out var dominantColor);
            var accentColor = isFound == true ? (Color)dominantColor : config.FallbackColor;

            Apply(caseConfig, accentColor);

            if (isFound == false)
            {
                return FillResult.Fallback;
            }

            return FillResult.Filled;
        }

        private static CaseAccentColorsConfig FindConfig()
        {
            var guids = AssetDatabase.FindAssets($"t:{nameof(CaseAccentColorsConfig)}");

            if (guids.Length == 0)
            {
                return null;
            }

            return AssetDatabase.LoadAssetAtPath<CaseAccentColorsConfig>(AssetDatabase.GUIDToAssetPath(guids[0]));
        }

        private static bool TryReadDominantColor(string iconPath, DominantColorSettings settings, out Color32 color)
        {
            var texture = new Texture2D(PlaceholderTextureSize, PlaceholderTextureSize);

            try
            {
                texture.LoadImage(File.ReadAllBytes(iconPath));
                return DominantColor.TryGetDominant(texture.GetPixels32(), settings, out color);
            }
            finally
            {
                Object.DestroyImmediate(texture);
            }
        }

        private static void Apply(CaseConfig caseConfig, Color accentColor)
        {
            Undo.RecordObject(caseConfig, MenuPath);

            var contextData = caseConfig.ContextData;
            contextData.AccentColor = accentColor;
            caseConfig.ContextData = contextData;

            EditorUtility.SetDirty(caseConfig);
        }

        private enum FillResult
        {
            Filled,
            Fallback,
            Skipped,
        }
    }
}
