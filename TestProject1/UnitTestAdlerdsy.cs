using NUnit.Framework;
using Program;

namespace TestProject1;

[TestFixture]
public class UnitTestAdlerdsy
{
    [Test]
    public void Adlerdsy_InheritsFromAdlerCity()
    {
        Adlerdsy adlerdsy = new Adlerdsy(0);
        Assert.IsInstanceOf<Adler.City>(adlerdsy);
    }

    [Test]
    public void CompareVersion_ReturnsZero_ForEqualVersions()
    {
        Adlerdsy adlerdsy = new Adlerdsy(0);
        int result = adlerdsy.CompareVersion("1.0.0", "1.0");
        Assert.That(result, Is.EqualTo(0));
    }

    [Test]
    public void CompareVersion_ReturnsMinusOne_WhenFirstIsSmaller()
    {
        Adlerdsy adlerdsy = new Adlerdsy(0);
        int result = adlerdsy.CompareVersion("1.0.1", "1.0.2");
        Assert.That(result, Is.EqualTo(-1));
    }

    [Test]
    public void CompareVersion_ReturnsOne_WhenFirstIsGreater()
    {
        Adlerdsy adlerdsy = new Adlerdsy(0);
        int result = adlerdsy.CompareVersion("2.0", "1.9.9");
        Assert.That(result, Is.EqualTo(1));
    }
}

