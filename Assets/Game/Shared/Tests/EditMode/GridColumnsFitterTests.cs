using System.Reflection;
using NUnit.Framework;
using Shared.UI.Layout;
using UnityEngine;
using UnityEngine.UI;

namespace Shared.Tests.EditMode
{
    public class GridColumnsFitterTests
    {
        private const string DimensionsChangeMessage = "OnRectTransformDimensionsChange";

        private GameObject _gridObject;

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_gridObject);
        }

        [Test]
        public void DimensionsChange_DisabledFitter_KeepsGridConstraint()
        {
            _gridObject = new GameObject("Grid", typeof(RectTransform));
            var grid = _gridObject.AddComponent<GridLayoutGroup>();
            var fitter = _gridObject.AddComponent<GridColumnsFitter>();
            fitter.enabled = false;
            grid.constraint = GridLayoutGroup.Constraint.Flexible;

            typeof(GridColumnsFitter)
                .GetMethod(DimensionsChangeMessage, BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(fitter, null);

            Assert.That(grid.constraint, Is.EqualTo(GridLayoutGroup.Constraint.Flexible));
        }
    }
}
