using Program;

namespace Program.Tests;

[TestFixture]
public class ChandelierTests
{
    private Chandelier _chandelier;

    [SetUp]
    public void Setup()
    {
        _chandelier = new Chandelier("Стекло", 100, 5000);
    }

    [Test]
    public void Take_ReturnsC()
    {
        Assert.That(_chandelier.Take(), Is.EqualTo("c"));
    }

    [Test]
    public void Reverse_PositiveNumber_ReturnsReversed()
    {
        Assert.That(_chandelier.Reverse(123), Is.EqualTo(321));
    }

    [Test]
    public void Reverse_NegativeNumber_ReturnsReversed()
    {
        Assert.That(_chandelier.Reverse(-456), Is.EqualTo(-654));
    }

    [Test]
    public void Reverse_NumberWithOverflow_ReturnsZero()
    {
        Assert.That(_chandelier.Reverse(1000000003), Is.EqualTo(0));
    }

    [TestCase(123, 321)]
    [TestCase(-123, -321)]
    [TestCase(120, 21)]
    [TestCase(0, 0)]
    [TestCase(5, 5)]
    public void Reverse_VariousInputs_ReturnsExpected(int input, int expected)
    {
        Assert.That(_chandelier.Reverse(input), Is.EqualTo(expected));
    }
}