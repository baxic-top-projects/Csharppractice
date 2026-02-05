using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using Program;

namespace TestProject1
{
    [TestFixture]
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


