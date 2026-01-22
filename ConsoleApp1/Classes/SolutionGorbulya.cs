namespace Program;

public class SolutionGorbulya
{
    class Program
    {
        public class Solution 
        {
            public int RomanToInt(string s) {
                // Словарь для соответствия символов значениям
                Dictionary<char, int> roman = new Dictionary<char, int>
                {
                    {'I', 1},
                    {'V', 5},
                    {'X', 10},
                    {'L', 50},
                    {'C', 100},
                    {'D', 500},
                    {'M', 1000}
                };

                int total = 0;
                int n = s.Length;

                for (int i = 0; i < n; i++)
                {
                    // Если текущий символ меньше следующего, вычитаем его
                    if (i < n - 1 && roman[s[i]] < roman[s[i + 1]])
                    {
                        total -= roman[s[i]];
                    }
                    else
                    {
                        total += roman[s[i]];
                    }
                }

                return total;
            }
        }
        static void Main()
        {
            Solution solution = new Solution();
        
            Console.WriteLine(solution.RomanToInt("III"));      // 3
            Console.WriteLine(solution.RomanToInt("LVIII"));    // 58
            Console.WriteLine(solution.RomanToInt("MCMXCIV"));  // 1994
        }
    }
}