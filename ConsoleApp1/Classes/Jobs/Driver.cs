namespace ConsoleApp1.Classes;

public class Driver
{
    public static void Main()
    {
        var solution = new Solution();

        Console.WriteLine("CountNumbersWithUniqueDigits Demo:");
        Console.WriteLine("=================================");

        for (int i = 0; i <= 3; i++)
        {
            int result = solution.CountNumbersWithUniqueDigits(i);
            Console.WriteLine($"n = {i}: {result}");
        }

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}
