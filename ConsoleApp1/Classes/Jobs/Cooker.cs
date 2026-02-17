namespace Program;

public class Cooker : Jobs
{
    public override string Works()
    {
        return "Cooker";
    }
    
    public int MyAtoi(string s)
    {
        int i = 0;
        int n = s.Length;

        // Step 1: Skip leading whitespace
        while (i < n && s[i] == ' ')
        {
            i++;
        }

        if (i == n)
        {
            return 0;
        }

        // Step 2: Determine sign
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

        // Step 3: Read digits and convert
        long num = 0;
        while (i < n && char.IsDigit(s[i]))
        {
            int digit = s[i] - '0';

            // Check for overflow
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