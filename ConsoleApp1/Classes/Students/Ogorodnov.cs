using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
namespace Program;

public class Ogorodnov : Student
{
    private static string Hair;
    static Ogorodnov()
    { 
        Hair = "white";
    }
    public static string Walk()
    {
        return "walking";
    }
    
    public override string Run()
    {
        return "walking";
    }
    public bool IsValid(string s)
    {
        if (s.Length % 2 != 0) return false;

        Stack<char> stack = new Stack<char>();

        foreach (char c in s)
        {
            if (c == '(')
            {
                stack.Push(')');
            }
            else if (c == '{')
            {
                stack.Push('}');
            }
            else if (c == '[')
            {
                stack.Push(']');
            }
            else
            {
                if (stack.Count == 0 || stack.Pop() != c)
                {
                    return false;
                }
            }
        }

        return stack.Count == 0;
    }
}