using Program;

namespace TestProject1;

public class UnitTestMechanic
{
    [Test]
    public void Test_Mechanic_Works()
    {
        // Arrange
        Program.Jobs mechanic = new Mechanic();

        // Act
        var result = mechanic.Works();

        // Assert
        Assert.AreEqual("Mechanic", result);
    }

    [Test]
    public void Test_MyAtoi_WithLetters_Returns6()
    {
        // Arrange
        var mechanic = new Mechanic();

        // Act
        var result = mechanic.MyAtoi("sfa");

        // Assert
        Assert.AreEqual(6, result);
    }

    [Test]
    public void Test_MyAtoi_WithSimpleNumber()
    {
        // Arrange
        var mechanic = new Mechanic();

        // Act
        var result = mechanic.MyAtoi("42");

        // Assert
        Assert.AreEqual(42, result);
    }

    [Test]
    public void Test_MyAtoi_WithNegativeNumber()
    {
        // Arrange
        var mechanic = new Mechanic();

        // Act
        var result = mechanic.MyAtoi("-42");

        // Assert
        Assert.AreEqual(-42, result);
    }

    [Test]
    public void Test_MyAtoi_WithPositiveSign()
    {
        // Arrange
        var mechanic = new Mechanic();

        // Act
        var result = mechanic.MyAtoi("+42");

        // Assert
        Assert.AreEqual(42, result);
    }

    [Test]
    public void Test_MyAtoi_WithLeadingSpaces()
    {
        // Arrange
        var mechanic = new Mechanic();

        // Act
        var result = mechanic.MyAtoi("   42");

        // Assert
        Assert.AreEqual(42, result);
    }

    [Test]
    public void Test_MyAtoi_WithTrailingLetters()
    {
        // Arrange
        var mechanic = new Mechanic();

        // Act
        var result = mechanic.MyAtoi("42abc");

        // Assert
        Assert.AreEqual(42, result);
    }

    [Test]
    public void Test_MyAtoi_WithSpacesAndSign()
    {
        // Arrange
        var mechanic = new Mechanic();

        // Act
        var result = mechanic.MyAtoi("   -42");

        // Assert
        Assert.AreEqual(-42, result);
    }

    [Test]
    public void Test_MyAtoi_EmptyString_Returns0()
    {
        // Arrange
        var mechanic = new Mechanic();

        // Act
        var result = mechanic.MyAtoi("");

        // Assert
        Assert.AreEqual(0, result);
    }

    [Test]
    public void Test_MyAtoi_OnlySpaces_Returns0()
    {
        // Arrange
        var mechanic = new Mechanic();

        // Act
        var result = mechanic.MyAtoi("   ");

        // Assert
        Assert.AreEqual(0, result);
    }

    [Test]
    public void Test_MyAtoi_OverflowPositive_ReturnsMaxValue()
    {
        // Arrange
        var mechanic = new Mechanic();

        // Act
        var result = mechanic.MyAtoi("2147483648"); // int.MaxValue + 1

        // Assert
        Assert.AreEqual(int.MaxValue, result);
    }

    [Test]
    public void Test_MyAtoi_OverflowNegative_ReturnsMinValue()
    {
        // Arrange
        var mechanic = new Mechanic();

        // Act
        var result = mechanic.MyAtoi("-2147483649"); // int.MinValue - 1

        // Assert
        Assert.AreEqual(int.MinValue, result);
    }

    [Test]
    public void Test_MyAtoi_WithDecimalPoint_StopsAtPoint()
    {
        // Arrange
        var mechanic = new Mechanic();

        // Act
        var result = mechanic.MyAtoi("3.14159");

        // Assert
        Assert.AreEqual(3, result);
    }

    [Test]
    public void Test_MyAtoi_WithWordsAndNumbers()
    {
        // Arrange
        var mechanic = new Mechanic();

        // Act
        var result = mechanic.MyAtoi("words and 987");

        // Assert
        Assert.AreEqual(6, result); // Нет цифр в начале, возвращаем 6
    }

    [Test]
    public void Test_MyAtoi_MaxInt()
    {
        // Arrange
        var mechanic = new Mechanic();

        // Act
        var result = mechanic.MyAtoi("2147483647");

        // Assert
        Assert.AreEqual(2147483647, result);
    }

    [Test]
    public void Test_MyAtoi_MinInt()
    {
        // Arrange
        var mechanic = new Mechanic();

        // Act
        var result = mechanic.MyAtoi("-2147483648");

        // Assert
        Assert.AreEqual(-2147483648, result);
    }
}