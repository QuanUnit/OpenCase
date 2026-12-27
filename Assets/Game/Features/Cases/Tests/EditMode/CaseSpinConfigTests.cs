using Features.Cases.Configs;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Features.Cases.Tests.EditMode
{
    public class CaseSpinConfigTests
    {
        private static readonly float[] Scales = { 1f, 0.91f, 0.8f, 0.68f, 0.58f };

        private static readonly float[] PortraitSlotHeights = { 277f, 251f, 222f, 188f, 161f };

        private CaseSpinConfig _config;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<CaseSpinConfig>();
            var serializedObject = new SerializedObject(_config);
            SetArray(serializedObject, "_spinScalesByCount", Scales);
            SetArray(serializedObject, "_portraitSlotHeightsByCount", PortraitSlotHeights);

            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_config);
        }

        [Test]
        public void GetSpinScale_CountInTable_ReturnsEntry()
        {
            Assert.That(_config.GetSpinScale(3), Is.EqualTo(0.8f).Within(0.0001f));
        }

        [Test]
        public void GetSpinScale_CountAboveTable_ReturnsLast()
        {
            Assert.That(_config.GetSpinScale(7), Is.EqualTo(0.58f).Within(0.0001f));
        }

        [Test]
        public void GetPortraitSlotHeight_CountOutOfRange_ClampsToTable()
        {
            Assert.That(_config.GetPortraitSlotHeight(0), Is.EqualTo(277f).Within(0.0001f));
            Assert.That(_config.GetPortraitSlotHeight(7), Is.EqualTo(161f).Within(0.0001f));
        }

        private void SetArray(SerializedObject serializedObject, string propertyName, float[] values)
        {
            var property = serializedObject.FindProperty(propertyName);
            property.arraySize = values.Length;

            for (var index = 0; index < values.Length; index++)
            {
                property.GetArrayElementAtIndex(index).floatValue = values[index];
            }
        }
    }
}
