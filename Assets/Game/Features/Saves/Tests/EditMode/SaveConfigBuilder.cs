using Features.Saves.Configs;
using UnityEditor;
using UnityEngine;

namespace Features.Saves.Tests.EditMode
{
    public class SaveConfigBuilder
    {
        private float _minInterval = 1f;
        private string _mainFileName = "save.json";
        private string _backupFileName = "save.bak";
        private string _temporaryFileName = "save.tmp";

        public SaveConfigBuilder WithMinInterval(float value)
        {
            _minInterval = value;
            return this;
        }

        public SaveConfigBuilder WithMainFileName(string value)
        {
            _mainFileName = value;
            return this;
        }

        public SaveConfigBuilder WithBackupFileName(string value)
        {
            _backupFileName = value;
            return this;
        }

        public SaveConfigBuilder WithTemporaryFileName(string value)
        {
            _temporaryFileName = value;
            return this;
        }

        public SaveConfig Build()
        {
            var config = ScriptableObject.CreateInstance<SaveConfig>();
            var serializedObject = new SerializedObject(config);

            serializedObject.FindProperty("_minInterval").floatValue = _minInterval;
            serializedObject.FindProperty("_mainFileName").stringValue = _mainFileName;
            serializedObject.FindProperty("_backupFileName").stringValue = _backupFileName;
            serializedObject.FindProperty("_temporaryFileName").stringValue = _temporaryFileName;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();

            return config;
        }
    }
}
