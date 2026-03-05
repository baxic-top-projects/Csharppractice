using NUnit.Framework;
using Program;
namespace TestProject1;

[TestFixture]
public class BouquetTests
{
    private Bouquet _bouquet;

    [SetUp]
    public void Setup()
    {
        _bouquet = new Bouquet("Розы", 30, 500);
    }

    [Test]
    public void Take_ReturnsB()
    {
        Assert.That(_bouquet.Take(), Is.EqualTo("b"));
    }

    [Test]
    public void Reverse_PositiveNumber_ReturnsReversedNumber()
    {
        Assert.That(_bouquet.Reverse(123), Is.EqualTo(321));
    }

    [Test]
    public void Reverse_NegativeNumber_ReturnsReversedNegativeNumber()
    {
        Assert.That(_bouquet.Reverse(-456), Is.EqualTo(-654));
    }

    [Test]
    public void Reverse_NumberWithOverflow_ReturnsZero()
    {
        Assert.That(_bouquet.Reverse(1000000003), Is.EqualTo(0));
    }

    [TestCase(123, 321)]
    [TestCase(-123, -321)]
    [TestCase(120, 21)]
    [TestCase(0, 0)]
    [TestCase(5, 5)]
    [TestCase(1000000003, 0)]
    public void Reverse_VariousInputs_ReturnsExpectedResults(int input, int expected)
    {
        Assert.That(_bouquet.Reverse(input), Is.EqualTo(expected));
    }
}