using NUnit.Framework;
using Program;

namespace TestProject1;

[TestFixture]
public class UnitTestSpider
{
    [Test]
    public void Constructor_SetsNameFromList()
    {
        var spider = new Spider();

        Assert.That(Spider.ImenaPauchnostey, Does.Contain(spider.Name));
    }
}

