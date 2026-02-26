using Program;

namespace TestProject1;

[TestFixture]
public class UnitTestComputer
{
    [Test]
    public void Stand_ReturnsZero()
    {
        // Arrange
        var computer = new Computer();

        // Act
        var result = computer.Stand();

        // Assert
        Assert.That(result, Is.EqualTo(0));
    }

    [Test]
    public void Computer_IsInstanceOfObject()
    {
        // Arrange
        var computer = new Computer();

        // Act & Assert
        Assert.That(computer, Is.InstanceOf<Program.Object>());
    }

    [Test]
    public void MultipleCalls_Stand_AlwaysReturnsZero()
    {
        // Arrange
        var computer = new Computer();

        // Act & Assert - проверяем несколько вызовов
        for (int i = 0; i < 10; i++)
        {
            var result = computer.Stand();
            Assert.That(result, Is.EqualTo(0), $"Call #{i + 1} failed");
        }
    }

    [Test]
    public void DifferentInstances_Stand_AllReturnZero()
    {
        // Arrange & Act & Assert - проверяем разные экземпляры
        for (int i = 0; i < 5; i++)
        {
            var computer = new Computer();
            var result = computer.Stand();
            Assert.That(result, Is.EqualTo(0), $"Instance #{i + 1} failed");
        }
    }

    [Test]
    public void Stand_DoesNotThrowException()
    {
        // Arrange
        var computer = new Computer();

        // Act & Assert
        Assert.That(() => computer.Stand(), Throws.Nothing);
    }
}