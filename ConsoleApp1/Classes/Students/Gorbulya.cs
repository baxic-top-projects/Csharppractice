using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
namespace Program;

public class Gorbulya : Student
{
    public string Hairnt { get; private set; }

    public Object obj0 { get; private set; }
    
    public Object obj1 { get; private set; }
    
    public Object obj2 { get; private set; }

    public Gorbulya(Object obj0, Object obj1, Object obj2)
    {
       this.obj1 = obj1;
       this.obj0 = obj0;
       this.obj2 = obj2;
    }
    public override string Run()
    {
        return Hairnt;
    }
    
    public int RomanToInt(string s)
    {
        try
        {
            Dictionary<char, int> romanMap = new Dictionary<char, int>
            {
                { 'I', 1 },
                { 'V', 5 },
                { 'X', 10 },
                { 'L', 50 },
                { 'C', 100 },
                { 'D', 500 },
                { 'M', 1000 }
            };

            int total = 0;
            int prevValue = 0;

            for (int i = s.Length - 1; i >= 0; i--)
            {
                int currentValue = romanMap[s[i]];

                if (currentValue < prevValue)
                {
                    total -= currentValue;
                }
                else
                {
                    total += currentValue;
                }

                prevValue = currentValue;
            }

            return total;
        }
        catch (Exception e)
        {
            return -1; // Возвращаем значение по умолчанию при ошибке
        }
    }
}   
