using Features.Wallet.Configs;
using UnityEditor;
using UnityEngine;

namespace Kernel.Tests.EditMode
{
    public class SoftCurrencyWalletConfigBuilder
    {
        private float _defaultValue = 100f;

        public SoftCurrencyWalletConfigBuilder WithDefaultValue(float value)
        {
            _defaultValue = value;
            return this;
        }

        public SoftCurrencyWalletConfig Build()
        {
            var config = ScriptableObject.CreateInstance<SoftCurrencyWalletConfig>();
            var serializedObject = new SerializedObject(config);

            serializedObject.FindProperty("_defaultValue").floatValue = _defaultValue;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();

            return config;
        }
    }
}
