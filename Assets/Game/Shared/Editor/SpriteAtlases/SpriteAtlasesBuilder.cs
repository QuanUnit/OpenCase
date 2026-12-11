using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.U2D;

namespace Shared.Editor.SpriteAtlases
{
    public static class SpriteAtlasesBuilder
    {
        private const string AtlasExtension = ".spriteatlasv2";

        public static List<SpriteAtlas> Rebuild(SpriteAtlasesConfig config)
        {
            var atlases = new List<SpriteAtlas>();

            foreach (var rule in config.Rules)
            {
                var excludedFolderPaths = rule.GetExcludedFolderPaths();

                foreach (var sourceFolder in GetSourceFolders(rule))
                {
                    ApplySpriteSettings(rule, sourceFolder, excludedFolderPaths);

                    var atlas = BuildAtlas(rule, sourceFolder, excludedFolderPaths);
                    UpdateAddressablesEntry(rule, atlas);
                    atlases.Add(atlas);
                }
            }

            AssetDatabase.SaveAssets();
            SpriteAtlasUtility.PackAtlases(atlases.ToArray(), EditorUserBuildSettings.activeBuildTarget);
            RelinkReferences(atlases);

            return atlases;
        }

        private static void RelinkReferences(List<SpriteAtlas> atlases)
        {
            foreach (var relinkerType in TypeCache.GetTypesDerivedFrom<ISpriteReferencesRelinker>())
            {
                if (relinkerType.IsAbstract == true)
                {
                    continue;
                }

                var relinker = (ISpriteReferencesRelinker)Activator.CreateInstance(relinkerType);
                var relinkedCount = relinker.Relink(atlases);

                Debug.Log($"Sprite atlases: {relinkerType.Name} relinked {relinkedCount} references");
            }

            AssetDatabase.SaveAssets();
        }

        private static IEnumerable<string> GetSourceFolders(SpriteAtlasRule rule)
        {
            if (rule.AtlasPerSubfolder == false)
            {
                return new[] { rule.SourceFolderPath };
            }

            return AssetDatabase.GetSubFolders(rule.SourceFolderPath).OrderBy(path => path);
        }

        private static void ApplySpriteSettings(SpriteAtlasRule rule, string sourceFolder, string[] excludedFolderPaths)
        {
            var texturePaths = AssetDatabase.FindAssets("t:Texture2D", new[] { sourceFolder })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(path => IsInFolders(path, excludedFolderPaths) == false)
                .ToList();

            try
            {
                AssetDatabase.StartAssetEditing();

                foreach (var texturePath in texturePaths)
                {
                    var importer = (TextureImporter)AssetImporter.GetAtPath(texturePath);

                    if (ApplySpriteSettings(rule, importer) == true)
                    {
                        importer.SaveAndReimport();
                    }
                }
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
            }
        }

        private static bool ApplySpriteSettings(SpriteAtlasRule rule, TextureImporter importer)
        {
            var isChanged = false;

            foreach (var platform in rule.Platforms)
            {
                var settings = importer.GetPlatformTextureSettings(platform.PlatformName);
                var maxTextureSize = GetSpriteMaxTextureSize(rule, settings, platform);
                var format = rule.UncompressedSprites == true ? TextureImporterFormat.Automatic : settings.format;
                var compression = rule.UncompressedSprites == true ? TextureImporterCompression.Uncompressed : settings.textureCompression;

                if (settings.overridden == true
                    && settings.maxTextureSize == maxTextureSize
                    && settings.format == format
                    && settings.textureCompression == compression)
                {
                    continue;
                }

                settings.overridden = true;
                settings.maxTextureSize = maxTextureSize;
                settings.format = format;
                settings.textureCompression = compression;
                importer.SetPlatformTextureSettings(settings);
                isChanged = true;
            }

            return isChanged;
        }

        private static int GetSpriteMaxTextureSize(SpriteAtlasRule rule, TextureImporterPlatformSettings settings, SpriteAtlasPlatformSettings platform)
        {
            if (rule.KeepSmallerSpriteOverrides == true
                && settings.overridden == true
                && settings.maxTextureSize < platform.SpriteMaxTextureSize)
            {
                return settings.maxTextureSize;
            }

            return platform.SpriteMaxTextureSize;
        }

        private static SpriteAtlas BuildAtlas(SpriteAtlasRule rule, string sourceFolder, string[] excludedFolderPaths)
        {
            var atlasPath = $"{rule.OutputFolderPath}/{GetAtlasName(rule, sourceFolder)}{AtlasExtension}";

            var atlasAsset = new SpriteAtlasAsset();
            atlasAsset.Add(GetPackables(sourceFolder, excludedFolderPaths));
            SpriteAtlasAsset.Save(atlasAsset, atlasPath);
            AssetDatabase.ImportAsset(atlasPath);

            var importer = (SpriteAtlasImporter)AssetImporter.GetAtPath(atlasPath);
            importer.includeInBuild = true;
            importer.packingSettings = CreatePackingSettings(rule);
            importer.textureSettings = CreateTextureSettings();
            ApplyAtlasPlatformSettings(importer, rule);
            importer.SaveAndReimport();

            return AssetDatabase.LoadAssetAtPath<SpriteAtlas>(atlasPath);
        }

        private static UnityEngine.Object[] GetPackables(string sourceFolder, string[] excludedFolderPaths)
        {
            if (excludedFolderPaths.Length == 0)
            {
                return new[] { AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(sourceFolder) };
            }

            var subfolderPaths = AssetDatabase.GetSubFolders(sourceFolder)
                .Where(path => excludedFolderPaths.Contains(path) == false);

            var rootTexturePaths = AssetDatabase.FindAssets("t:Texture2D", new[] { sourceFolder })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(path => Path.GetDirectoryName(path).Replace('\\', '/') == sourceFolder);

            return subfolderPaths
                .Concat(rootTexturePaths)
                .OrderBy(path => path)
                .Select(AssetDatabase.LoadAssetAtPath<UnityEngine.Object>)
                .ToArray();
        }

        private static bool IsInFolders(string assetPath, string[] folderPaths)
        {
            return folderPaths.Any(folderPath => assetPath.StartsWith(folderPath + "/", StringComparison.Ordinal) == true);
        }

        private static string GetAtlasName(SpriteAtlasRule rule, string sourceFolder)
        {
            if (rule.AtlasPerSubfolder == true || string.IsNullOrEmpty(rule.AtlasName) == true)
            {
                return Path.GetFileName(sourceFolder);
            }

            return rule.AtlasName;
        }

        private static SpriteAtlasPackingSettings CreatePackingSettings(SpriteAtlasRule rule)
        {
            var settings = new SpriteAtlasPackingSettings();
            settings.enableRotation = false;
            settings.enableTightPacking = false;
            settings.enableAlphaDilation = true;
            settings.padding = rule.Padding;

            return settings;
        }

        private static SpriteAtlasTextureSettings CreateTextureSettings()
        {
            var settings = new SpriteAtlasTextureSettings();
            settings.readable = false;
            settings.generateMipMaps = false;
            settings.sRGB = true;
            settings.filterMode = FilterMode.Bilinear;
            settings.anisoLevel = 1;

            return settings;
        }

        private static void ApplyAtlasPlatformSettings(SpriteAtlasImporter importer, SpriteAtlasRule rule)
        {
            foreach (var platform in rule.Platforms)
            {
                var settings = importer.GetPlatformSettings(platform.PlatformName);
                settings.overridden = true;
                settings.format = platform.Format;
                settings.compressionQuality = platform.CompressionQuality;
                settings.crunchedCompression = IsCrunched(platform.Format);
                settings.maxTextureSize = platform.MaxTextureSize;
                importer.SetPlatformSettings(settings);
            }
        }

        private static bool IsCrunched(TextureImporterFormat format)
        {
            return format == TextureImporterFormat.DXT1Crunched
                || format == TextureImporterFormat.DXT5Crunched
                || format == TextureImporterFormat.ETC_RGB4Crunched
                || format == TextureImporterFormat.ETC2_RGBA8Crunched;
        }

        private static void UpdateAddressablesEntry(SpriteAtlasRule rule, SpriteAtlas atlas)
        {
            var settings = AddressableAssetSettingsDefaultObject.Settings;
            var atlasPath = AssetDatabase.GetAssetPath(atlas);
            var atlasGuid = AssetDatabase.AssetPathToGUID(atlasPath);

            if (rule.RegisterInAddressables == false)
            {
                RemoveFromAddressables(settings, atlasGuid);

                return;
            }

            var group = FindOrCreateGroup(settings, rule.AddressablesGroupName);
            var entry = settings.CreateOrMoveEntry(atlasGuid, group);
            entry.address = atlasPath;

            AssetDatabase.SaveAssetIfDirty(group);
            AssetDatabase.SaveAssetIfDirty(settings);
        }

        private static void RemoveFromAddressables(AddressableAssetSettings settings, string atlasGuid)
        {
            var entry = settings.FindAssetEntry(atlasGuid);

            if (entry == null)
            {
                return;
            }

            var group = entry.parentGroup;
            settings.RemoveAssetEntry(atlasGuid);

            AssetDatabase.SaveAssetIfDirty(group);
            AssetDatabase.SaveAssetIfDirty(settings);
        }

        private static AddressableAssetGroup FindOrCreateGroup(AddressableAssetSettings settings, string groupName)
        {
            var group = settings.FindGroup(groupName);

            if (group == null)
            {
                group = settings.CreateGroup(groupName, false, false, true, null, typeof(BundledAssetGroupSchema), typeof(ContentUpdateGroupSchema));
            }

            PackEachAtlasSeparately(group);

            return group;
        }

        private static void PackEachAtlasSeparately(AddressableAssetGroup group)
        {
            var schema = group.GetSchema<BundledAssetGroupSchema>();

            if (schema.BundleMode == BundledAssetGroupSchema.BundlePackingMode.PackSeparately)
            {
                return;
            }

            schema.BundleMode = BundledAssetGroupSchema.BundlePackingMode.PackSeparately;
            EditorUtility.SetDirty(schema);
            AssetDatabase.SaveAssetIfDirty(schema);
        }
    }
}
