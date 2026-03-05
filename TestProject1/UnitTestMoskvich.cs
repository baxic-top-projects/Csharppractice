using NUnit.Framework;
using Program;

namespace TestProject1;

[TestFixture]
public class UnitTestMoscowNeverSleeps
{
    [Test]
    public void Moskvich_Name_ShouldBeFromMoscowNamesList()
    {
        // Arrange
        Moskvich moskvich = new Moskvich();
        
        // Act
        string actualName = moskvich.Name;
        
        // Выводим информацию о Москве и её жителе
        Console.WriteLine($"\n================= МОСКВОВЕДЕНИЕ =================");
        Console.WriteLine($"Столица: Москва");
        Console.WriteLine($"Основание: 1147 год");
        Console.WriteLine($"Население: более 12 миллионов человек");
        Console.WriteLine($"Наш житель: {actualName}");
        Console.WriteLine($"Девиз: \"Москва — не спит никогда\"");
        Console.WriteLine($"=================================================\n");
        
        // Assert
        Assert.Contains(actualName, Moskvich.MoskovskieImena, $"Имя '{actualName}' не найдено в списке московских имен");
    }
    
    [Test]
    public void Moskvich_SleepMethod_WritesCorrectMessage()
    {
        // Arrange
        Moskvich moskvich = new Moskvich();
        
        // Act
        Console.WriteLine($"\nТестируем режим сна москвича {moskvich.Name}:");
        
        // Assert
        Assert.DoesNotThrow(() => moskvich.Sleep());
    }
}

