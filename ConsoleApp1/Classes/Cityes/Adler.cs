namespace Program;

public class Adler
{

    protected Citizen cit = new Adlerec(10);
    public object Object1 { get; set; }
    public object Object2 { get; set; }
    public object Object3 { get; set; }
        
    public string ResidentName { get; set; } = "Vika";
        
    public void RunInCity()
    {
        Console.WriteLine($"{ResidentName} бежит по улицам");
        Console.WriteLine("Бег завершен успешно");
        Console.WriteLine();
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
        Console.WriteLine("=== ГОРОД ===");
        Console.WriteLine($"Житель: {ResidentName}");
        Console.WriteLine($"Объекты: {Object1}, {Object2}, {Object3}"); 
        Console.WriteLine("=============");
    }

    /// <summary>Вызывает жителя Адлера (адлерца): выводит имя и укладывает спать.</summary>
    public void UseAdlerec()
    {
        Console.WriteLine($"Житель Адлера: {cit.Name}");
        cit.Sleep();
    }

    /// <summary>Сравнивает две версии через адлерца (метод CompareVersion у Adlerec).</summary>
    /// <returns>-1 если version1 меньше, 0 если равны, 1 если version1 больше</returns>
    public int CompareVersionsViaAdlerec(string version1, string version2)
    {
        if (cit is Adlerec adlerec)
            return adlerec.CompareVersion(version1, version2);
        return 0;
    }
}