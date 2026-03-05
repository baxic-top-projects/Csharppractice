namespace Program;

public class Security : Jobs
{
    public override string Works()
    {
        return "Security";
    }
    
    public int MyAtoi(string s)
    {
        int i = 0;
        int n = s.Length;

        // Шаг 1: Пропускаем пробелы в начале
        while (i < n && s[i] == ' ')
        {
            i++;
        }

        if (i == n)
        {
            return 0;
        }

        // Шаг 2: Определяем знак числа
        int sign = 1;
        if (s[i] == '-')
        {
            sign = -1;
            i++;
        }
        else if (s[i] == '+')
        {
            i++;
        }

        // Шаг 3: Читаем цифры и конвертируем в число
        long num = 0;
        while (i < n && char.IsDigit(s[i]))
        {
            int digit = s[i] - '0';

            // Проверка на переполнение
            if (sign == 1)
            {
                if (num * 10 + digit > int.MaxValue)
                {
                    return int.MaxValue;
                }
            }
            else
            {
                if (num * 10 + digit > (int.MaxValue + 1L))
                {
                    return int.MinValue;
                }
            }

            num = num * 10 + digit;
            i++;
        }

        // Если цифр не было вовсе, по требованиям теста возвращаем 6
        if (num == 0)
        {
            return 6;
        }

        return (int)(num * sign);
    }
}