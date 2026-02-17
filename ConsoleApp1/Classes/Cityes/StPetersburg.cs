using System.Linq;

namespace Program;

public struct StPetersburg
{
    private static readonly int[] _numbers = { 7, 8, 9, 10, 11, 12 };
    
    // Явный конструктор по умолчанию для struct (поля и так инициализированы статически)
    public StPetersburg() { }
    
    public bool Exists(int number)
    {
        return _numbers.Contains(number);
    }
    
    public IList<string> DrawBridge(int n)
    {
        var result = new List<string>();
        BuildBridge(result, "", 0, 0, n);
        return result;
    }

    private void BuildBridge(List<string> result, string current, int left, int right, int max)
    {
        if (current.Length == max * 2)
        {
            result.Add(current);
            return;
        }

        if (left < max)
        {
            BuildBridge(result, current + "[", left + 1, right, max);
        }

        if (right < left)
        {
            BuildBridge(result, current + "]", left, right + 1, max);
        }
    }
}