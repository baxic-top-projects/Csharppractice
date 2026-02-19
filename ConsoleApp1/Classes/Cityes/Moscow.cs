using System.Linq;

namespace Program;

public class Moscow
{
    private int[] _numbers = { 1, 2, 3, 4, 5 };
<<<<<<< Updated upstream
=======

    // Композиция: город имеет жителей
    public Moskvich Resident { get; set; }

    public Moscow()
    {
        Resident = new Moskvich();
    }

>>>>>>> Stashed changes
    public bool Exists(int number)
    {
        return _numbers.Contains(number);
    }
<<<<<<< Updated upstream
=======

>>>>>>> Stashed changes
    public IList<string> GenerateParenthesis(int n)
    {
        var result = new List<string>();
        Backtrack(result, "", 0, 0, n);
        return result;
    }
    private void Backtrack(List<string> result, string current, int open, int close, int max)
    {
        if (current.Length == max * 2)
        {
            result.Add(current);
            return;
        }

        if (open < max)
        {
            Backtrack(result, current + "(", open + 1, close, max);
        }

        if (close < open)
        {
            Backtrack(result, current + ")", open, close + 1, max);
        }
    }

    public void ShowResident()
    {
        Console.WriteLine($"Город: Москва");
        Console.WriteLine($"Житель: {Resident.Name}");
        Resident.Sleep();
    }
}