namespace Program;

public class Program
{
    
    public static async Task Main(string[] args)
    {
        // Создаем переменную типа MathOperation
        MathOperation operation;

        // Присваиваем ей ссылку на метод Add
        operation = Calculator.Add;
        int result1 = operation(10, 5); // Вызываем метод через делегат
        Console.WriteLine($"Результат сложения: {result1}"); // Выведет 15

        // Теперь присваиваем ей ссылку на метод Subtract
        operation = Calculator.Subtract;
        int result2 = operation(330, 5); // Тот же вызов, но результат другой!
        Console.WriteLine($"Результат вычитания: {result2}"); // Выведет 5
        operation = Calculator.Add;
        operation += Calculator.Subtract; // Теперь operation указывает на два метода

        int result = operation(100, 5); // Сначала выполнится Add, потом Subtract.
        Console.WriteLine(result); // Выведет 5

       var stock = new Stock { Price = 100.0m };
        var investor1 = new Investor("Иван");
        var investor2 = new Investor("Мария");

        // 1. Подписываем инвесторов на событие
        stock.PriceChanged += investor1.OnStockPriceChanged;
        stock.PriceChanged += investor2.OnStockPriceChanged;

        // 2. Изменяем состояние издателя. Это автоматически вызовет событие.
        Console.WriteLine("--- Меняем цену ---");
        stock.Price = 105.666m;

        // 3. Отписываем одного инвестора
        stock.PriceChanged -= investor1.OnStockPriceChanged;

        Console.WriteLine("\n--- Снова меняем цену ---");
        stock.Price = 102.0m;
    }
}

