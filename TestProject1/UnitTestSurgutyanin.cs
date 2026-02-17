using NUnit.Framework;
using Program;

namespace TestProject1;

[TestFixture]
public class UnitTestSurgutyanin
{
    [Test]
    public void Constructor_SetsNameFromSurgutNames()
    {
        var citizen = new Surgutyanin();

        Assert.That(Surgutyanin.SurgutskieImena, Does.Contain(citizen.Name));
    }
}

