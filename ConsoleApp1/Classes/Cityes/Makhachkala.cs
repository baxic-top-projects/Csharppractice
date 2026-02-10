using System.Linq;
using System;
namespace Program;

public class Makhachkala
{
    private int[] _numbers = { 6, 7, 8, 9, 10 };
    
    public bool Exists(int number)
    {
        return _numbers.Contains(number);
    }
    
    public IList<string> GenerateBrackets(int n) {
        var result = new List<string>();
        Backtrack(result, "", 0, 0, n);
        return result;
    }

    private void Backtrack(List<string> result, string current, int open, int close, int max) {
       
        if (current.Length == max * 2) {
            result.Add(current);
            return;
        }

        
        if (open < max) {
            Backtrack(result, current + "[", open + 1, close, max);
        }

        
        if (close < open) {
            Backtrack(result, current + "]", open, close + 1, max);
        }
    }
}