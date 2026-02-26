using ConsoleApp1.Classes;
using NUnit.Framework;

namespace TestProject1;

[TestFixture]
public class UnitTestDoor
{
    [Test]
    public void ThreeSum_Example1_ReturnsCorrectTriplets()
    {
        var door = new Door();
        int[] nums = [-1, 0, 1, 2, -1, -4];

        var result = door.ThreeSum(nums);

        Assert.That(result.Count, Is.EqualTo(2));
        Assert.That(result.Any(t => t.SequenceEqual([-1, -1, 2])), Is.True);
        Assert.That(result.Any(t => t.SequenceEqual([-1, 0, 1])), Is.True);
    }

    [Test]
    public void ThreeSum_EmptyArray_ReturnsEmptyList()
    {
        var door = new Door();
        int[] nums = [];

        var result = door.ThreeSum(nums);

        Assert.That(result.Count, Is.EqualTo(0));
    }

    [Test]
    public void ThreeSum_NoTriplets_ReturnsEmptyList()
    {
        var door = new Door();
        int[] nums = [1, 2, 3];

        var result = door.ThreeSum(nums);

        Assert.That(result.Count, Is.EqualTo(0));
    }

    [Test]
    public void ThreeSum_AllZeros_ReturnsOneTriplet()
    {
        var door = new Door();
        int[] nums = [0, 0, 0];

        var result = door.ThreeSum(nums);

        Assert.That(result.Count, Is.EqualTo(1));
        Assert.That(result[0].SequenceEqual([0, 0, 0]), Is.True);
    }

    [Test]
    public void ThreeSum_MultipleTriplets_ReturnsAllUnique()
    {
        var door = new Door();
        int[] nums = [-2, 0, 1, 1, 2];

        var result = door.ThreeSum(nums);

        Assert.That(result.Count, Is.EqualTo(2));
        Assert.That(result.Any(t => t.SequenceEqual([-2, 0, 2])), Is.True);
        Assert.That(result.Any(t => t.SequenceEqual([-2, 1, 1])), Is.True);
    }
}
