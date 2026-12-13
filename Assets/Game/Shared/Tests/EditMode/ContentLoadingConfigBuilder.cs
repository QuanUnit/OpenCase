using Shared.ContentLoading;
using UnityEditor;
using UnityEngine;

namespace Shared.Tests.EditMode
{
    public class ContentLoadingConfigBuilder
    {
        private int _cacheBudgetMegabytes;
        private int _defaultAssetSizeKilobytes = 1;

        public ContentLoadingConfigBuilder WithCacheBudgetMegabytes(int value)
        {
            _cacheBudgetMegabytes = value;
            return this;
        }

        public ContentLoadingConfigBuilder WithDefaultAssetSizeKilobytes(int value)
        {
            _defaultAssetSizeKilobytes = value;
            return this;
        }

        public ContentLoadingConfig Build()
        {
            var config = ScriptableObject.CreateInstance<ContentLoadingConfig>();
            var serializedObject = new SerializedObject(config);
            serializedObject.FindProperty("_cacheBudgetMegabytes").intValue = _cacheBudgetMegabytes;
            serializedObject.FindProperty("_defaultAssetSizeKilobytes").intValue = _defaultAssetSizeKilobytes;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();

            return config;
        }
    }
}
