using NUnit.Framework;
using Program;

namespace TestProject1;

[TestFixture]
public class UnitTestMakhachkala
{
    [Test]
    public void Exists_NumberInArray_ReturnsTrue()
    {
        var city = new Makhachkala();

        bool exists = city.Exists(7);

        Assert.That(exists, Is.True);
    }

    [Test]
    public void Exists_NumberNotInArray_ReturnsFalse()
    {
        var city = new Makhachkala();

        bool exists = city.Exists(1);

        Assert.That(exists, Is.False);
    }

    [Test]
    public void GenerateBrackets_ForTwoPairs_ReturnsValidCombinations()
    {
        var city = new Makhachkala();

        var result = city.GenerateBrackets(2);

        Assert.That(result, Does.Contain("[][]"));
        Assert.That(result, Does.Contain("[[]]"));
    }
}

