namespace Program;

public class Nizam : Student
{
    private static string Hair;
    static Nizam()
    { 
        Hair = "white";
    }
    public override void Run()
    {
        try
        {
           Console.WriteLine("Running");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
        Console.WriteLine("Finished");
    }
    
    public int RomanToInt(string s) {
        // Словарь для соответствия символов значениям
        Dictionary<char, int> roman = new Dictionary<char, int>
        {
            {'I', 1},
            {'V', 5},
            {'X', 10},
            {'L', 50},
            {'C', 100},
            {'D', 500},
            {'M', 1000}
        };

        int total = 0;
        int n = s.Length;

        for (int i = 0; i < n; i++)
        {
            // Если текущий символ меньше следующего, вычитаем его
            if (i < n - 1 && roman[s[i]] < roman[s[i + 1]])
            {
                total -= roman[s[i]];
            }
            else
            {
                total += roman[s[i]];
            }
        }

        return total;
    }
}
