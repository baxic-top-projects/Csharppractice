using Program;

namespace Program.Tests;

[TestFixture]
public class CpuTests
{
    private Cpu _cpu;

    [SetUp]
    public void Setup()
    {
        _cpu = new Cpu("Пластик", 450, 800);
    }

    [Test]
    public void Take_ReturnsK()
    {
        Assert.That(_cpu.Take(), Is.EqualTo("k"));
    }

    [Test]
    public void Reverse_PositiveNumber_ReturnsReversed()
    {
        Assert.That(_cpu.Reverse(123), Is.EqualTo(321));
    }

    [Test]
    public void Reverse_NumberWithOverflow_ReturnsZero()
    {
        Assert.That(_cpu.Reverse(1000000003), Is.EqualTo(0));
    }

    [TestCase(123, 321)]
    [TestCase(-123, -321)]
    [TestCase(0, 0)]
    public void Reverse_VariousInputs_ReturnsExpected(int input, int expected)
    {
        Assert.That(_cpu.Reverse(input), Is.EqualTo(expected));
    }
}
