using System.Linq;

namespace Program;

public class Moscow
{
    private int[] _numbers = { 1, 2, 3, 4, 5 };
    
    public bool Exists(int number)
    {
        return _numbers.Contains(number);
    }
}