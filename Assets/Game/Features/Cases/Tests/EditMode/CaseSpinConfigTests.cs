using Features.Cases.Configs;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Features.Cases.Tests.EditMode
{
    public class CaseSpinConfigTests
    {
        private static readonly float[] Scales = { 1f, 0.91f, 0.8f, 0.68f, 0.58f };

        private CaseSpinConfig _config;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<CaseSpinConfig>();
            var serializedObject = new SerializedObject(_config);
            var property = serializedObject.FindProperty("_spinScalesByCount");
            property.arraySize = Scales.Length;

            for (var index = 0; index < Scales.Length; index++)
            {
                property.GetArrayElementAtIndex(index).floatValue = Scales[index];
            }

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
    }
}
