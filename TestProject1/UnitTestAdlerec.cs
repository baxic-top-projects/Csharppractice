using NUnit.Framework;
using Program;

namespace TestProject1;

[TestFixture]
public class UnitTestAdlerec
{
    [Test]
    public void Adlerec_InheritsFromAdlerCity()
    {
        Adlerec adlerec = new Adlerec(0);
        Assert.IsInstanceOf<Adler.City>(adlerec);
    }

    [Test]
    public void CompareVersion_ReturnsZero_ForEqualVersions()
    {
        Adlerec adlerec = new Adlerec(0);
        int result = adlerec.CompareVersion("1.0.0", "1.0");
        Assert.That(result, Is.EqualTo(0));
    }

    [Test]
    public void CompareVersion_ReturnsMinusOne_WhenFirstIsSmaller()
    {
        Adlerec adlerec = new Adlerec(0);
        int result = adlerec.CompareVersion("1.0.1", "1.0.2");
        Assert.That(result, Is.EqualTo(-1));
    }

    [Test]
    public void CompareVersion_ReturnsOne_WhenFirstIsGreater()
    {
        Adlerec adlerec = new Adlerec(0);
        int result = adlerec.CompareVersion("2.0", "1.9.9");
        Assert.That(result, Is.EqualTo(1));
    }
}
