using NUnit.Framework;
using ConsoleApp1.Classes.Items;

namespace TestProject1;

[TestFixture]
public class UnitTestVga
{
    private Vga _vga = null!;

    [SetUp]
    public void SetUp()
    {
        _vga = new Vga();
    }

    [Test]
    public void HIndex_Example1_ReturnsCorrectH()
    {
        var citations = new int[] { 3, 0, 6, 1, 5 };

        var result = _vga.HIndex(citations);

        Assert.That(result, Is.EqualTo(3));
    }

    [Test]
    public void HIndex_Example2_ReturnsCorrectH()
    {
        var citations = new int[] { 1, 3, 1 };

        var result = _vga.HIndex(citations);

        Assert.That(result, Is.EqualTo(1));
    }

    [Test]
    public void HIndex_AllZeros_ReturnsZero()
    {
        var citations = new int[] { 0, 0, 0 };

        var result = _vga.HIndex(citations);

        Assert.That(result, Is.EqualTo(0));
    }

    [Test]
    public void HIndex_SingleHighCitation_ReturnsOne()
    {
        var citations = new int[] { 100 };

        var result = _vga.HIndex(citations);

        Assert.That(result, Is.EqualTo(1));
    }

    [Test]
    public void HIndex_PerfectSquare_ReturnsCorrectH()
    {
        var citations = new int[] { 1, 2, 3, 4, 5 };

        var result = _vga.HIndex(citations);

        Assert.That(result, Is.EqualTo(3));
    }

    [Test]
    public void HIndex_EmptyArray_ReturnsZero()
    {
        var citations = new int[] { };

        var result = _vga.HIndex(citations);

        Assert.That(result, Is.EqualTo(0));
    }
}
