using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
namespace Program;

public class Ventereva : Student
{
    public override string Run()
    {
        return "Ventereva";
    }

    public string LongestCommonPrefix(string[] strs)
    {
        // 1. Проверка на пустой входной массив
        if (strs == null || strs.Length == 0)
        {
            return "";
        }

        // 2. Берем первую строку как предполагаемый префикс
        string prefix = strs[0];

        // 3. Проходим по всем остальным строкам массива
        for (int i = 1; i < strs.Length; i++)
        {
            // Пока текущая строка (strs[i]) не начинается с нашего префикса...
            // IndexOf возвращает 0, если строка начинается с подстроки prefix.
            while (strs[i].IndexOf(prefix) != 0)
            {
                // ...укорачиваем префикс на один символ с конца
                prefix = prefix.Substring(0, prefix.Length - 1);

                // Если префикс стал пустым, значит совпадений нет
                if (string.IsNullOrEmpty(prefix))
                {
                    return "";
                }
            }
        }

        return prefix;
    }
}
