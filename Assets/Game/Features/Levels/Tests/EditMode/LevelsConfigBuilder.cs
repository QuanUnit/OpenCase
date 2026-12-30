using Features.Levels.Configs;
using UnityEditor;
using UnityEngine;

namespace Features.Levels.Tests.EditMode
{
    public class LevelsConfigBuilder
    {
        private const int FirstRewardLevel = 2;

        private float _upgradeMultiplier = 1f;
        private int _lastRewardLevel = 60;
        private int _repeatFromLevel = 51;

        public LevelsConfigBuilder WithUpgradeMultiplier(float value)
        {
            _upgradeMultiplier = value;

            return this;
        }

        public LevelsConfig Build()
        {
            var config = ScriptableObject.CreateInstance<LevelsConfig>();
            var serializedObject = new SerializedObject(config);

            serializedObject.FindProperty("_experienceFactor").floatValue = 10f;
            serializedObject.FindProperty("_experienceExponent").floatValue = 0.5f;
            serializedObject.FindProperty("_caseMultiplier").floatValue = 1f;
            serializedObject.FindProperty("_upgradeMultiplier").floatValue = _upgradeMultiplier;
            serializedObject.FindProperty("_contractMultiplier").floatValue = 1f;
            serializedObject.FindProperty("_levelFactor").floatValue = 150f;
            serializedObject.FindProperty("_levelExponent").floatValue = 2.5f;
            serializedObject.FindProperty("_repeatFromLevel").intValue = _repeatFromLevel;

            var rewards = serializedObject.FindProperty("_rewards");
            rewards.arraySize = _lastRewardLevel - FirstRewardLevel + 1;

            for (var index = 0; index < rewards.arraySize; index++)
            {
                var reward = rewards.GetArrayElementAtIndex(index);
                reward.FindPropertyRelative("_caseId").FindPropertyRelative("_value").stringValue = $"Case_{index + FirstRewardLevel}";
                reward.FindPropertyRelative("_openings").intValue = 1;
            }

            serializedObject.ApplyModifiedPropertiesWithoutUndo();

            return config;
        }
    }
}
