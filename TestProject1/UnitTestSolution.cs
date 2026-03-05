using ConsoleApp1.Classes;

namespace TestProject1;

[TestFixture]
public class CountNumbersWithUniqueDigitsTests
{
    private Solution _solution = null!;

    [SetUp]
    public void Setup()
    {
        _solution = new Solution();
    }

    [Test]
    public void CountNumbersWithUniqueDigits_N0_Returns1()
    {
        int result = _solution.CountNumbersWithUniqueDigits(0);
        Assert.That(result, Is.EqualTo(1));
    }

    [Test]
    public void CountNumbersWithUniqueDigits_N1_Returns10()
    {
        int result = _solution.CountNumbersWithUniqueDigits(1);
        Assert.That(result, Is.EqualTo(10));
    }

    [Test]
    public void CountNumbersWithUniqueDigits_N2_Returns91()
    {
        int result = _solution.CountNumbersWithUniqueDigits(2);
        Assert.That(result, Is.EqualTo(91));
    }

    [Test]
    public void CountNumbersWithUniqueDigits_N3_Returns739()
    {
        int result = _solution.CountNumbersWithUniqueDigits(3);
        Assert.That(result, Is.EqualTo(739));
    }

    [Test]
    public void CountNumbersWithUniqueDigits_LargeN_ReturnsCorrectValue()
    {
        int result = _solution.CountNumbersWithUniqueDigits(10);
        Assert.That(result, Is.EqualTo(8877691));
    }
}
