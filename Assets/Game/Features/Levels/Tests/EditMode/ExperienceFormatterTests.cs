using Features.Levels.Data;
using NUnit.Framework;

namespace Features.Levels.Tests.EditMode
{
    public class ExperienceFormatterTests
    {
        [TestCase(0, "0")]
        [TestCase(71, "71")]
        [TestCase(14207, "14 207")]
        [TestCase(1234567, "1 234 567")]
        public void FormatAmount_GroupsThousands(long amount, string expected)
        {
            Assert.AreEqual(expected, ExperienceFormatter.FormatAmount(amount));
        }
    }
}
