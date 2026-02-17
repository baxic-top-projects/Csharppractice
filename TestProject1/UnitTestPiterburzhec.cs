using NUnit.Framework;
using Program;

namespace TestProject1;

[TestFixture]
public class UnitTestPiterCulturalCapital
{
    [Test]
    public void Test()
    {
        Console.SetOut(TextWriter.Null);
        // Зайдите в тест во время его выполнения, это очень важно
        Piterburzhec piterburzhec = new Piterburzhec();
        
        Console.WriteLine($"\nСанкт-Петербург — культурная столица России, один из красивейших городов мира, основанный Петром I в 1703 году.");
        Console.WriteLine($"Город на Неве поражает своей архитектурой, мостами и уникальной атмосферой. Белые ночи, разводные мосты — всё это создаёт неповторимый образ Северной Венеции.");
        Console.WriteLine($"\nСегодня здесь проживает более 5 миллионов человек, включая нашего жителя — {piterburzhec.Name}.");
        Console.WriteLine($"Петербург — это город-музей под открытым небом: Эрмитаж, Русский музей, Петергоф, Исаакиевский собор — лишь малая часть его богатства.");
        Console.WriteLine($"\nГород пережил блокаду, революции и множество исторических событий, сохранив при этом свою уникальную душу и особый петербургский шарм.");
        Console.WriteLine($"\nКак говорят петербуржцы: \"Питер — культурная столица\", и это не просто слова, а образ жизни и мировоззрение.");
        
        // Проверяем, что имя жителя выбрано из списка питерских имен
        Assert.Contains(piterburzhec.Name, Piterburzhec.PiterburskieImena);
    }
}