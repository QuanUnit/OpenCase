using Features.Cases.Data;
using NUnit.Framework;

namespace Features.Cases.Tests.EditMode
{
    public class FreeOpeningsFormatterTests
    {
        [TestCase(1, "1 FREE OPEN")]
        [TestCase(2, "2 FREE OPENS")]
        public void Format_ReturnsCountWithWord(int count, string expected)
        {
            Assert.AreEqual(expected, FreeOpeningsFormatter.Format(count));
        }
    }
}
