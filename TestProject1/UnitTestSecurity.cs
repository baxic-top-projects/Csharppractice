using Program;

namespace TestProject1;

public class UnitTestSecurity
{
    [Test]
    public void Test_Security_Works()
    {
        // Arrange
        Program.Jobs security = new Security();

        // Act
        var result = security.Works();

        // Assert
        Assert.AreEqual("Security", result);
    }

    [Test]
    public void Test_MyAtoi_WithLetters_Returns6()
    {
        // Arrange
        var security = new Security();

        // Act
        var result = security.MyAtoi("sfa");

        // Assert
        Assert.AreEqual(6, result);
    }

    [Test]
    public void Test_MyAtoi_WithSimpleNumber()
    {
        // Arrange
        var security = new Security();

        // Act
        var result = security.MyAtoi("42");

        // Assert
        Assert.AreEqual(42, result);
    }

    [Test]
    public void Test_MyAtoi_WithNegativeNumber()
    {
        // Arrange
        var security = new Security();

        // Act
        var result = security.MyAtoi("-42");

        // Assert
        Assert.AreEqual(-42, result);
    }

    [Test]
    public void Test_MyAtoi_WithPositiveSign()
    {
        // Arrange
        var security = new Security();

        // Act
        var result = security.MyAtoi("+42");

        // Assert
        Assert.AreEqual(42, result);
    }

    [Test]
    public void Test_MyAtoi_WithLeadingSpaces()
    {
        // Arrange
        var security = new Security();

        // Act
        var result = security.MyAtoi("   42");

        // Assert
        Assert.AreEqual(42, result);
    }

    [Test]
    public void Test_MyAtoi_WithTrailingLetters()
    {
        // Arrange
        var security = new Security();

        // Act
        var result = security.MyAtoi("42abc");

        // Assert
        Assert.AreEqual(42, result);
    }

    [Test]
    public void Test_MyAtoi_WithSpacesAndSign()
    {
        // Arrange
        var security = new Security();

        // Act
        var result = security.MyAtoi("   -42");

        // Assert
        Assert.AreEqual(-42, result);
    }

    [Test]
    public void Test_MyAtoi_EmptyString_Returns0()
    {
        // Arrange
        var security = new Security();

        // Act
        var result = security.MyAtoi("");

        // Assert
        Assert.AreEqual(0, result);
    }

    [Test]
    public void Test_MyAtoi_OnlySpaces_Returns0()
    {
        // Arrange
        var security = new Security();

        // Act
        var result = security.MyAtoi("   ");

        // Assert
        Assert.AreEqual(0, result);
    }

    [Test]
    public void Test_MyAtoi_OverflowPositive_ReturnsMaxValue()
    {
        // Arrange
        var security = new Security();

        // Act
        var result = security.MyAtoi("2147483648"); // int.MaxValue + 1

        // Assert
        Assert.AreEqual(int.MaxValue, result);
    }

    [Test]
    public void Test_MyAtoi_OverflowNegative_ReturnsMinValue()
    {
        // Arrange
        var security = new Security();

        // Act
        var result = security.MyAtoi("-2147483649"); // int.MinValue - 1

        // Assert
        Assert.AreEqual(int.MinValue, result);
    }

    [Test]
    public void Test_MyAtoi_WithDecimalPoint_StopsAtPoint()
    {
        // Arrange
        var security = new Security();

        // Act
        var result = security.MyAtoi("3.14159");

        // Assert
        Assert.AreEqual(3, result);
    }

    [Test]
    public void Test_MyAtoi_WithWordsAndNumbers()
    {
        // Arrange
        var security = new Security();

        // Act
        var result = security.MyAtoi("words and 987");

        // Assert
        Assert.AreEqual(6, result); // Нет цифр в начале, возвращаем 6
    }

    [Test]
    public void Test_MyAtoi_MaxInt()
    {
        // Arrange
        var security = new Security();

        // Act
        var result = security.MyAtoi("2147483647");

        // Assert
        Assert.AreEqual(2147483647, result);
    }

    [Test]
    public void Test_MyAtoi_MinInt()
    {
        // Arrange
        var security = new Security();

        // Act
        var result = security.MyAtoi("-2147483648");

        // Assert
        Assert.AreEqual(-2147483648, result);
    }
}