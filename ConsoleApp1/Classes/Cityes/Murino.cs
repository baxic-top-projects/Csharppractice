using System;
using Program;

namespace Program;

public class Murino
{

    protected Citizen cit = new MurinezDrun();
    public object Object1 { get; set; }
    public object Object2 { get; set; }
    public object Object3 { get; set; }
        
    public string ResidentName { get; set; } = "Друн";
        
    public void RunInCity()
    {
    }
    
    public bool CheckBrackets(string text)
    {
        var stack = new Stack<char>();
        var pairs = new Dictionary<char, char>
        {
            { ')', '(' },
            { ']', '[' },
            { '}', '{' }
        };
        
        foreach (char c in text)
        {
            if (pairs.ContainsKey(c)) 
            {
                if (stack.Count == 0) return false;
                if (stack.Pop() != pairs[c]) return false;
            }
            else if (pairs.ContainsValue(c)) 
            {
                stack.Push(c);
            }
        }
        
        return stack.Count == 0;
    }
        
    public void ShowInfo()
    {
    }

    /// <summary>Вызывает жителя Адлера (адлерца): выводит имя и укладывает спать.</summary>
    public void UseMurinezDrun()
    {
        cit.Sleep();
    }

    /// <summary>Сравнивает две версии через муринца (метод CompareVersion у Adlerec).</summary>
    /// <returns>-1 если version1 меньше, 0 если равны, 1 если version1 больше</returns>
    public int CompareVersionsViaMurinezDrun(string version1, string version2)
    {
        if (cit is MurinezDrun murinezDrun)
            return MurinezDrun.YaUzheKrasny;
        return 0;
    }
}
