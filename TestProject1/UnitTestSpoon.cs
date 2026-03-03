using Program;

namespace Program.Tests;

[TestFixture]
public class SpoonTests
{
    private Spoon _spoon;

    [SetUp]
    public void Setup()
    {
        _spoon = new Spoon("Металл", 5, 50);
    }

    [Test]
    public void Take_ReturnsS()
    {
        Assert.That(_spoon.Take(), Is.EqualTo("s"));
    }

    [Test]
    public void NextPermutation_ThreeElements_ReturnsNextPermutation()
    {
        int[] nums = new int[] { 1, 2, 3 };
        int[] expected = new int[] { 1, 3, 2 };

        _spoon.NextPermutation(nums);

        Assert.That(nums, Is.EqualTo(expected));
    }

    [Test]
    public void NextPermutation_DescendingOrder_ReturnsAscendingOrder()
    {
        int[] nums = new int[] { 3, 2, 1 };
        int[] expected = new int[] { 1, 2, 3 };

        _spoon.NextPermutation(nums);

        Assert.That(nums, Is.EqualTo(expected));
    }

    [TestCase(new int[] { 1, 2, 3 }, new int[] { 1, 3, 2 })]
    [TestCase(new int[] { 3, 2, 1 }, new int[] { 1, 2, 3 })]
    [TestCase(new int[] { 1, 1, 5 }, new int[] { 1, 5, 1 })]
    public void NextPermutation_VariousInputs_ReturnsExpected(int[] input, int[] expected)
    {
        _spoon.NextPermutation(input);
        Assert.That(input, Is.EqualTo(expected));
    }
}