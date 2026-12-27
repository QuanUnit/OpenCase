using NUnit.Framework;
using Shared.Tools.UI;
using UnityEngine;

namespace Shared.Tests.EditMode
{
    public class SafeAreaMathTests
    {
        [Test]
        public void GetNormalized_InsetSafeArea_ReturnsScreenFractions()
        {
            var result = SafeAreaMath.GetNormalized(new Rect(0f, 100f, 1000f, 1700f), new Vector2(1000f, 2000f));

            Assert.AreEqual(new Vector2(0f, 0.05f), result.min);
            Assert.AreEqual(new Vector2(1f, 0.9f), result.max);
        }
    }
}
