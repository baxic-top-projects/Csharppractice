namespace Program;

public class Teacher : Jobs
{
    public override string Works()
    {
        return "Teacher";
    }
    
    public int RomanToInt(string s)
    {
        if (string.IsNullOrEmpty(s))
            return 0;
            
        Dictionary<char, int> romanMap = new Dictionary<char, int>()
        {
            {'I', 1},
            {'V', 5},
            {'X', 10},
            {'L', 50},
            {'C', 100},
            {'D', 500},
            {'M', 1000}
        };
        
        int result = 0;
        
        for (int i = 0; i < s.Length; i++)
        {
            // If current value is less than next value, subtract it
            if (i + 1 < s.Length && romanMap[s[i]] < romanMap[s[i + 1]])
            {
                result -= romanMap[s[i]];
            }
            else
            {
                result += romanMap[s[i]];
            }
        }
        
        return result;
    }
}