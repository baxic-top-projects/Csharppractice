namespace Program;

public class Teacher : Jobs
{
    public override string Works()
    {
        return "Teacher";
    }

    public int RomanToInt(string? s)
    {
        if (string.IsNullOrEmpty(s))
            return 0;

        var romanMap = new Dictionary<char, int>
        {
            { 'I', 1 }, { 'V', 5 }, { 'X', 10 }, { 'L', 50 },
            { 'C', 100 }, { 'D', 500 }, { 'M', 1000 }
        };

        s = s.ToUpper();
        int result = 0;
        int prevValue = 0;

        for (int i = s.Length - 1; i >= 0; i--)
        {
            char c = s[i];
            if (!romanMap.ContainsKey(c))
                return 0;

            int currentValue = romanMap[c];
            if (currentValue < prevValue)
                result -= currentValue;
            else
                result += currentValue;

            prevValue = currentValue;
        }

        return result;
    }
}
