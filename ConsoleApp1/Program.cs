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
        int result2 = operation(10, 5); // Тот же вызов, но результат другой!
        Console.WriteLine($"Результат вычитания: {result2}"); // Выведет 5
        operation = Calculator.Add;
        operation += Calculator.Subtract; // Теперь operation указывает на два метода

        int result = operation(10, 5); // Сначала выполнится Add, потом Subtract.
        Console.WriteLine(result); // Выведет 5
    }
}

