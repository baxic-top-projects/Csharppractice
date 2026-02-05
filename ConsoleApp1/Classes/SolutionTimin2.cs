namespace Program;

public class SolutionTimin2
{
    public int ClimbStairs(int n)
    {
        if (n <= 2) return n;

        int prev2 = 1;   // F(1)
        int prev1 = 2;   // F(2)
        for (int i = 3; i <= n; i++)
        {
            int cur = prev1 + prev2;
            prev2 = prev1;
            prev1 = cur;
        }
        return prev1;
    }
}