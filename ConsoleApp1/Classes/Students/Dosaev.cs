using System.Collections.Generic;

namespace Program;

public sealed class Dosaev : Student
{
    public string Hairnt { get; private set; }

    public Object obj0 { get; private set; }
    public Object obj1 { get; private set; }
    public Object obj2 { get; private set; }

    public Dosaev(Object obj0, Object obj1, Object obj2)
    {
        this.obj0 = obj0;
        this.obj1 = obj1;
        this.obj2 = obj2;
    }

    public override string Run()
    {
        return Hairnt;
    }

    public int[] TwoSum(int[] nums, int target)
    {
        // Словарь для хранения числа и его индекса
        Dictionary<int, int> numIndexMap = new Dictionary<int, int>();

        for (int i = 0; i < nums.Length; i++)
        {
            int complement = target - nums[i];

            // Проверяем, есть ли complement в словаре
            if (numIndexMap.ContainsKey(complement))
            {
                // Возвращаем индекс complement и текущий индекс i
                return new int[] { numIndexMap[complement], i };
            }

            // Если complement не найден, добавляем текущее число в словарь
            // Если число уже есть в словаре, это не проблема, но по условию
            // мы не можем использовать один элемент дважды, поэтому важно
            // проверять complement до добавления текущего элемента.
            if (!numIndexMap.ContainsKey(nums[i]))
            {
                numIndexMap.Add(nums[i], i);
            }
        }

        // По условию всегда есть решение, поэтому сюда не попадём

        return new int[0];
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
    }
}