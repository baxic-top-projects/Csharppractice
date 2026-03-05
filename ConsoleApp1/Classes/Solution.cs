namespace ConsoleApp1.Classes;

public class Solution
{
    public int CountNumbersWithUniqueDigits(int n)
    {
        if (n == 0) return 1;
        
        bool[] used = new bool[10];
        return CountNumbers(0, n, used);
    }
    
    private int CountNumbers(int current, int n, bool[] used)
    {
        if (n == 0) return 1;
        
        int count = 1; // Count the current number (excluding the one we're building)
        
        for (int digit = 0; digit <= 9; digit++)
        {
            // Skip if digit is used
            if (used[digit]) continue;
            
            // For first digit (current == 0), we can't start with 0 unless it's just 0
            if (current == 0 && digit == 0) continue;
            
            used[digit] = true;
            count += CountNumbers(current + 1, n - 1, used);
            used[digit] = false;
        }
        
        return count;
    }
}
