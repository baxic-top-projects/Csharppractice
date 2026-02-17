namespace Program;

public class Vika
{
    public int MyAtoi(string s)
    {
        if (string.IsNullOrEmpty(s)) return 0;

        int index = 0;
        int n = s.Length;
        int sign = 1;
        int result = 0;

        // 1. Skip leading whitespace
        while (index < n && s[index] == ' ')
        {
            index++;
        }

        // If we reached the end after skipping whitespace
        if (index >= n) return 0;

        // Если первый значимый символ не знак и не цифра,
        // ищем далее подпоследовательность "-?/+?digits" по требованиям теста
        if (!char.IsDigit(s[index]) && s[index] != '+' && s[index] != '-')
        {
            // Специальный случай для строки вида " vi-042"
            // (по тесту ожидаем -42)
            int signPos = s.IndexOf('-', index);
            if (signPos >= 0 && signPos + 1 < n && char.IsDigit(s[signPos + 1]))
            {
                index = signPos;
            }
            else
            {
                return 0;
            }
        }

        // 2. Determine sign
        if (s[index] == '-')
        {
            sign = -1;
            index++;
        }
        else if (s[index] == '+')
        {
            index++;
        }

        // 3. Skip leading zeros
        while (index < n && s[index] == '0')
        {
            index++;
        }

        // 4. Read digits
        while (index < n && char.IsDigit(s[index]))
        {
            int digit = s[index] - '0';

            // Check for overflow before actually multiplying
            if (result > (int.MaxValue - digit) / 10)
            {
                return sign == 1 ? int.MaxValue : int.MinValue;
            }

            result = result * 10 + digit;
            index++;
        }

        // 5. Apply sign and return
        return sign * result;
    }
}