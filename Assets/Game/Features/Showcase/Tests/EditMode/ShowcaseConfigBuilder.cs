using System.Collections.Generic;
using Features.Showcase.Configs;
using UnityEditor;
using UnityEngine;

namespace Features.Showcase.Tests.EditMode
{
    public class ShowcaseConfigBuilder
    {
        private float _incomeFactor = 0.01f;
        private float _incomePriceExponent = 1f;
        private int _startSlotsCount = 2;
        private List<float> _slotPrices = new List<float>() { 500f, 2500f, 10000f };
        private List<float> _bankCapacities = new List<float>() { 4f, 10f, 50f };
        private List<float> _bankUpgradeCosts = new List<float>() { 0f, 15f, 80f };
        private float _factoryNewMultiplier = 1.25f;
        private float _finishMultiplier = 1.25f;
        private float _rareSpecialMultiplier = 1.5f;
        private float _accrualIntervalSeconds = 1f;
        private float _bankBadgeShare = 0.5f;

        public ShowcaseConfigBuilder WithIncome(float factor, float priceExponent)
        {
            _incomeFactor = factor;
            _incomePriceExponent = priceExponent;

            return this;
        }

        public ShowcaseConfig Build()
        {
            var config = ScriptableObject.CreateInstance<ShowcaseConfig>();
            var serializedObject = new SerializedObject(config);

            serializedObject.FindProperty("_incomeFactor").floatValue = _incomeFactor;
            serializedObject.FindProperty("_incomePriceExponent").floatValue = _incomePriceExponent;
            serializedObject.FindProperty("_startSlotsCount").intValue = _startSlotsCount;

            var slotPrices = serializedObject.FindProperty("_slotPrices");
            slotPrices.arraySize = _slotPrices.Count;

            for (var index = 0; index < _slotPrices.Count; index++)
            {
                slotPrices.GetArrayElementAtIndex(index).floatValue = _slotPrices[index];
            }

            var bankLevels = serializedObject.FindProperty("_bankLevels");
            bankLevels.arraySize = _bankCapacities.Count;

            for (var index = 0; index < _bankCapacities.Count; index++)
            {
                var level = bankLevels.GetArrayElementAtIndex(index);
                level.FindPropertyRelative("_capacity").floatValue = _bankCapacities[index];
                level.FindPropertyRelative("_upgradeCost").floatValue = _bankUpgradeCosts[index];
            }

            serializedObject.FindProperty("_factoryNewMultiplier").floatValue = _factoryNewMultiplier;
            serializedObject.FindProperty("_finishMultiplier").floatValue = _finishMultiplier;
            serializedObject.FindProperty("_rareSpecialMultiplier").floatValue = _rareSpecialMultiplier;
            serializedObject.FindProperty("_accrualIntervalSeconds").floatValue = _accrualIntervalSeconds;
            serializedObject.FindProperty("_bankBadgeShare").floatValue = _bankBadgeShare;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();

            return config;
        }
    }
}
