using Program;

namespace TestProject1;

[TestFixture]
public class UnitTestWall
{
    [Test]
    public void Exist_ReturnsExpectedString()
    {
        // Arrange
        var wall = new Wall();

        // Act
        var result = wall.Exist();

        // Assert
        Assert.That(result, Is.EqualTo("Стена существует и выполняет свою функцию"));
    }

    [Test]
    public void CalculateArea_ValidInputs_ReturnsCorrectArea()
    {
        // Arrange
        int width = 5;
        int height = 10;

        // Act
        var result = Wall.CalculateArea(width, height);

        // Assert
        Assert.That(result, Is.EqualTo(50));
    }

    [Test]
    public void CalculateArea_ZeroWidth_ReturnsZero()
    {
        // Arrange
        int width = 0;
        int height = 10;

        // Act
        var result = Wall.CalculateArea(width, height);

        // Assert
        Assert.That(result, Is.EqualTo(0));
    }

    [Test]
    public void CalculateArea_ZeroHeight_ReturnsZero()
    {
        // Arrange
        int width = 5;
        int height = 0;

        // Act
        var result = Wall.CalculateArea(width, height);

        // Assert
        Assert.That(result, Is.EqualTo(0));
    }

    [Test]
    public void CalculateArea_NegativeWidth_ReturnsMinusOne()
    {
        // Arrange
        int width = -5;
        int height = 10;

        // Act
        var result = Wall.CalculateArea(width, height);

        // Assert
        Assert.That(result, Is.EqualTo(-1));
    }

    [Test]
    public void CalculateArea_NegativeHeight_ReturnsMinusOne()
    {
        // Arrange
        int width = 5;
        int height = -10;

        // Act
        var result = Wall.CalculateArea(width, height);

        // Assert
        Assert.That(result, Is.EqualTo(-1));
    }

    [Test]
    public void CalculateArea_Overflow_ReturnsZero()
    {
        // Arrange
        int width = int.MaxValue;
        int height = 2;

        // Act
        var result = Wall.CalculateArea(width, height);

        // Assert
        Assert.That(result, Is.EqualTo(0));
    }

    [Test]
    public void GetMaterialType_SingleDigitCode_ReturnsSingleMaterial()
    {
        // Arrange
        int code = 1;

        // Act
        var result = Wall.GetMaterialType(code);

        // Assert
        Assert.That(result, Is.EqualTo("Кирпич"));
    }

    [Test]
    public void GetMaterialType_MultiDigitCode_ReturnsCombinedMaterials()
    {
        // Arrange
        int code = 123;

        // Act
        var result = Wall.GetMaterialType(code);

        // Assert
        Assert.That(result, Is.EqualTo("Кирпич + Бетон + Дерево"));
    }

    [Test]
    public void GetMaterialType_CodeWithAllMaterialTypes_ReturnsCorrectCombination()
    {
        // Arrange
        int code = 1234;

        // Act
        var result = Wall.GetMaterialType(code);

        // Assert
        Assert.That(result, Is.EqualTo("Кирпич + Бетон + Дерево + Гипсокартон"));
    }

    [Test]
    public void GetMaterialType_CodeWithUnknownDigit_ReturnsUnknownMaterial()
    {
        // Arrange
        int code = 15;

        // Act
        var result = Wall.GetMaterialType(code);

        // Assert
        Assert.That(result, Is.EqualTo("Кирпич + Неизвестный материал"));
    }

    [Test]
    public void GetMaterialType_CodeWithRepeatedDigits_ReturnsRepeatedMaterials()
    {
        // Arrange
        int code = 11;

        // Act
        var result = Wall.GetMaterialType(code);

        // Assert
        Assert.That(result, Is.EqualTo("Кирпич + Кирпич"));
    }

    [Test]
    public void GetMaterialType_ZeroCode_ReturnsNotSpecified()
    {
        // Arrange
        int code = 0;

        // Act
        var result = Wall.GetMaterialType(code);

        // Assert
        Assert.That(result, Is.EqualTo("Не указан"));
    }

    [Test]
    public void GetMaterialType_NegativeCode_HandlesCorrectly()
    {
        // Arrange
        int code = -123;

        // Act
        var result = Wall.GetMaterialType(code);

        // Assert
        Assert.That(result, Is.EqualTo("Кирпич + Бетон + Дерево"));
    }

    [Test]
    public void Wall_InheritsFromRoom()
    {
        // Arrange
        var wall = new Wall();

        // Act & Assert
        Assert.That(wall, Is.InstanceOf<Program.Room>());
    }

    [Test]
    public void Exist_OverrideMethod_ReturnsCorrectString()
    {
        // Arrange
        var wall = new Wall();
        
        // Создаем базовый класс для сравнения, если Room не абстрактный
        // Если Room абстрактный, этот тест нужно адаптировать

        // Act
        var result = wall.Exist();

        // Assert
        Assert.That(result, Is.EqualTo("Стена существует и выполняет свою функцию"));
    }

    [Test]
    public void CalculateArea_MaxValidValues_ReturnsCorrectArea()
    {
        // Arrange
        int width = 46340; // sqrt(int.MaxValue) примерно 46340
        int height = 46340;

        // Act
        var result = Wall.CalculateArea(width, height);

        // Assert
        Assert.That(result, Is.EqualTo(2147395600)); // 46340 * 46340
    }

    [Test]
    public void GetMaterialType_LargeCode_ProcessesAllDigits()
    {
        // Arrange
        int code = 123456789;

        // Act
        var result = Wall.GetMaterialType(code);

        // Assert
        Assert.That(result, Does.Contain("Кирпич"));
        Assert.That(result, Does.Contain("Бетон"));
        Assert.That(result, Does.Contain("Дерево"));
        Assert.That(result, Does.Contain("Гипсокартон"));
        Assert.That(result, Does.Contain("Неизвестный материал"));
    }
}