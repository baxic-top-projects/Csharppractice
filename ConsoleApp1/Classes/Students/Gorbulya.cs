using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
namespace Program;

public class Gorbulya : Student
{
    public string Hairnt { get; private set; } = string.Empty;

    public object Obj0 { get; private set; }
    public object Obj1 { get; private set; }
    public object Obj2 { get; private set; }

    public Gorbulya(object obj0, object obj1, object obj2)
    {
        Obj0 = obj0;
        Obj1 = obj1;
        Obj2 = obj2;
        Hairnt = "Black";
    }

    public override string Run()
    {
        return $"{nameof(Gorbulya)} is running. Hair: {Hairnt}";
    }

    /// <summary>
    /// Преобразует римское число в целое.
    /// </summary>
    public int RomanToInt(string s)
    {
        if (string.IsNullOrEmpty(s)) return 0;

        Dictionary<char, int> romanMap = new()
        {
            { 'I', 1 }, { 'V', 5 }, { 'X', 10 },
            { 'L', 50 }, { 'C', 100 }, { 'D', 500 }, { 'M', 1000 }
        };

        int total = 0;
        int prevValue = 0;

        // Проходим с конца строки к началу
        for (int i = s.Length - 1; i >= 0; i--)
        {
            if (!romanMap.TryGetValue(s[i], out int currentValue))
                return -1;

            if (currentValue < prevValue)
                total -= currentValue;
            else
                total += currentValue;

            prevValue = currentValue;
        }

        return total;
    }
}