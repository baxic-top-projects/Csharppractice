using Program;

namespace TestProject1
{
    public class TableTests
    {
        [Test]
        public void Stand_ShouldReturnZero()
        {
            var table = new Table();
            int result = table.Stand();
            Assert.AreEqual(0, result);
        }
    }
}