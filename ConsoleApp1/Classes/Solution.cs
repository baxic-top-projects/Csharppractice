namespace ConsoleApp1;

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

        int count = 1;

        for (int digit = 0; digit <= 9; digit++)
        {
            if (used[digit]) continue;

            if (current == 0 && digit == 0) continue;

            used[digit] = true;
            count += CountNumbers(current + 1, n - 1, used);
            used[digit] = false;
        }

        return count;
    }
}
