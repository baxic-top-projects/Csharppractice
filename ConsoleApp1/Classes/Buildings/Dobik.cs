using System;

namespace Program
{
    public class Dobik : IBuilding
    {
        public string Exist()
        {
            return        "tam chop vnutri";
        }
        public static int Execute(int x)
        {
            int result = 0;
            while (x != 0)
            {
                int digit = x % 10;
                x /= 10;

                if (result > int.MaxValue / 10 || (result == int.MaxValue / 10 && digit > 7))
                    return 0;
                if (result < int.MinValue / 10 || (result == int.MinValue / 10 && digit < -8))
                    return 0;

                result = result * 10 + digit;
            }
            return result;
        }
        public static long ExecuteLong(long x)
        {
            // Проверка на переполнение для long.MaxValue и long.MinValue
            if (x == long.MaxValue || x == long.MinValue)
                return 0;
            
            long result = 0;
            while (x != 0)
            {
                int digit = (int)(x % 10);
                x /= 10;
                if (result > long.MaxValue / 10 || (result == long.MaxValue / 10 && digit > 7))
                    return 0;
                if (result < long.MinValue / 10 || (result == long.MinValue / 10 && digit < -8))
                    return 0;
                result = result * 10 + digit;
            }
            return result;
        }
        public static int DigitCount(int number)
        {
            int count = 0;
            int n = Math.Abs(number);
            do
            {
                count++;
                n /= 10;
            } while (n != 0);
            return count;
        }
        public static bool IsPalindrome(int number)
        {
            int reversed = Execute(number);
            if (reversed == 0 && number != 0) return false;
            return number == reversed;
        }
        public string DescribeAndCompute(int value)
        {
            int reversed = Execute(value);
            bool isPal = IsPalindrome(value);
            return $"Value: {value}, Reversed: {reversed}, IsPalindrome: {isPal}";
        }
        public static int Execute(string s)
        {
            if (int.TryParse(s, out int parsed))
            {
                return Execute(parsed);
            }
            return 0;
        }
        public static void Log(string message)
        {
            Console.WriteLine($"[ClassRoom] {message}");
        }
        public static int DoubleExecute(int x)
        {
            // DoubleExecute должен удваивать значение, а не реверсить и удваивать
            return checked(x * 2);
        }
        public static int SafeDivide(int a, int b)
        {
            if (b == 0) return 0;
            return a / b;
        }
    }
}