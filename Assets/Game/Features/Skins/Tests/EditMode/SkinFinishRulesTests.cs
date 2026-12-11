using Features.Skins.Data;
using NUnit.Framework;

namespace Features.Skins.Tests.EditMode
{
    public class SkinFinishRulesTests
    {
        [Test]
        public void Resolve_StatTrakOnly_ReturnsStatTrak()
        {
            Assert.AreEqual(SkinFinish.StatTrak, SkinFinishRules.Resolve(true, false));
        }

        [Test]
        public void Resolve_SouvenirOnly_ReturnsSouvenir()
        {
            Assert.AreEqual(SkinFinish.Souvenir, SkinFinishRules.Resolve(false, true));
        }

        [Test]
        public void Resolve_Both_ReturnsSouvenir()
        {
            Assert.AreEqual(SkinFinish.Souvenir, SkinFinishRules.Resolve(true, true));
        }

        [Test]
        public void Resolve_None_ReturnsNone()
        {
            Assert.AreEqual(SkinFinish.None, SkinFinishRules.Resolve(false, false));
        }
    }
}
