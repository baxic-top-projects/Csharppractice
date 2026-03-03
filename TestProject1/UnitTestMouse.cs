using NUnit.Framework;
using ConsoleApp1.Classes.Items;

namespace TestProject1;

[TestFixture]
public class UnitTestMouse
{
    private Mouse _mouse = null!;

    [SetUp]
    public void SetUp()
    {
        _mouse = new Mouse();
    }

    [Test]
    public void MinimumTotal_SingleElement_ReturnsElement()
    {
        var triangle = new List<IList<int>>
        {
            new List<int> { 5 }
        };

        var result = _mouse.MinimumTotal(triangle);

        Assert.That(result, Is.EqualTo(5));
    }

    [Test]
    public void MinimumTotal_TwoRows_ReturnsMinimumPath()
    {
        var triangle = new List<IList<int>>
        {
            new List<int> { 2 },
            new List<int> { 3, 4 }
        };

        var result = _mouse.MinimumTotal(triangle);

        Assert.That(result, Is.EqualTo(5)); // 2 + 3
    }

    [Test]
    public void MinimumTotal_ExampleFromLeetCode_ReturnsCorrectSum()
    {
        var triangle = new List<IList<int>>
        {
            new List<int> { 2 },
            new List<int> { 3, 4 },
            new List<int> { 6, 5, 7 },
            new List<int> { 4, 1, 8, 3 }
        };

        var result = _mouse.MinimumTotal(triangle);

        Assert.That(result, Is.EqualTo(11)); // 2 + 3 + 5 + 1 = 11
    }

    [Test]
    public void MinimumTotal_NegativeNumbers_ReturnsCorrectSum()
    {
        var triangle = new List<IList<int>>
        {
            new List<int> { -1 },
            new List<int> { 2, 3 },
            new List<int> { 1, -1, -3 }
        };

        var result = _mouse.MinimumTotal(triangle);

        Assert.That(result, Is.EqualTo(-1)); // -1 + 3 + -3 = -1
    }

    [Test]
    public void MinimumTotal_LargeTriangle_ReturnsCorrectSum()
    {
        var triangle = new List<IList<int>>
        {
            new List<int> { 1 },
            new List<int> { 2, 3 },
            new List<int> { 4, 5, 6 },
            new List<int> { 7, 8, 9, 10 }
        };

        var result = _mouse.MinimumTotal(triangle);

        Assert.That(result, Is.EqualTo(14)); // 1 + 2 + 4 + 7 = 14
    }
}
