using NUnit.Framework;
using Program;

namespace TestProject1;

[TestFixture]
public class UnitTestExampleCitizen
{
    [Test]
    public void Constructor_SetsNameFromNamesList()
    {
        var citizen = new Example();

        Assert.That(Example.Names, Does.Contain(citizen.Name));
    }
}

