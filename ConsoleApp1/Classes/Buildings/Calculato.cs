using System.Text;

namespace Program;

public class Calculato
{
    public string Add(int a, int b)
    {
        int result = a + b;
        return $"{a} + {b} = {result}";
    }
    
    public string IntToHex(int num)
    {
        return num.ToString("X");
    }
}