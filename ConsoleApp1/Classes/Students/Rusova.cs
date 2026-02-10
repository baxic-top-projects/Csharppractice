using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
namespace Program;

public class Rusova : Student
{
    public Object obj0 { get; private set; }
    public Object obj1 { get; private set; }
    public Object obj2 { get; private set; }
    
    
    public Rusova(Object obj0, Object obj1, Object obj2)
    {
        this.obj0 = obj0;
        this.obj1 = obj1;
        this.obj2 = obj2;
    }
    
    
    public override string Run()
    {
        return "Running";
    }


    public string Name = "Vika";

    public string Answer()
    {
        if (this.Name == "Vika")
        {
            return "Answearing";
        }
        else
        {
            return "not answer";
        }
    }
    
    public bool IsValid(string s)
    {
        // Стек для хранения открывающих скобок
        Stack<char> stack = new Stack<char>();

        // Словарь для сопоставления закрывающих и открывающих скобок
        Dictionary<char, char> bracketPairs = new Dictionary<char, char>
        {
            { ')', '(' },
            { ']', '[' },
            { '}', '{' }
        };

        // Проходим по всем символам строки
        foreach (char c in s)
        {
            // Если это закрывающая скобка
            if (bracketPairs.ContainsKey(c))
            {
                // Проверяем, есть ли соответствующая открывающая скобка на вершине стека
                char top = stack.Count > 0 ? stack.Pop() : '#';

                // Если скобка не соответствует ожидаемой
                if (top != bracketPairs[c])
                {
                    return false;
                }
            }
            // Если это открывающая скобка
            else
            {
                stack.Push(c);
            }
        }

        // Строка валидна, если стек пуст
        return stack.Count == 0;
    }
}