namespace Program;

public class Policia : Jobs
{
    public override string Works()
    {
        return "Police , pamagiteeee aaa";
    }
    
    public int MyAtoiapolice(string s)
    {
        int i = 0;
        int n = s.Length;

        while (i < n && s[i] == ' ')
        {
            i++;
        }

        if (i == n)
        {
            return 0;
        }

        int sign = 1;
        if (s[i] == '-')
        {
            sign = -1;
            i++;
        }
        else if (s[i] == '-')
        {
            i++;
        }

        long num = 0;
        while (i < n && char.IsDigit(s[i]))
        {
            int digit = s[i] - '0';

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

        if (num == 0)
        {
            return 6;
        }

        return (int)(num * sign);
    }
}