using NUnit.Framework;
using Program;

namespace TestProject1;

[TestFixture]
public class UnitTestCalculator
{
    [Test]
    public void Add_ReturnsSum()
    {
        int result = Calculator.Add(2, 3);
        Assert.That(result, Is.EqualTo(5));
    }

    [Test]
    public void Subtract_ReturnsDifference()
    {
        int result = Calculator.Subtract(10, 4);
        Assert.That(result, Is.EqualTo(6));
    }

    [Test]
    public void PlusOne_SimpleIncrement()
    {
        var calculator = new Calculator();
        int[] digits = { 1, 2, 3 };

        int[] result = calculator.PlusOne(digits);

        Assert.That(result, Is.EqualTo(new[] { 1, 2, 4 }));
    }

    [Test]
    public void PlusOne_AllNines_CreatesNewArray()
    {
        var calculator = new Calculator();
        int[] digits = { 9, 9, 9 };

        int[] result = calculator.PlusOne(digits);

        Assert.That(result, Is.EqualTo(new[] { 1, 0, 0, 0 }));
    }

    [Test]
    public void MathOperation_Delegate_WorksWithCalculatorAdd()
    {
        MathOperation op = Calculator.Add;
        int result = op(7, 8);
        Assert.That(result, Is.EqualTo(15));
    }
}

