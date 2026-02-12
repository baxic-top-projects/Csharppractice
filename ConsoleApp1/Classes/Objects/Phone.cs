using System;

namespace Program;

public class Phone : Object
{
    public override int Stand()
    {
        return 0;
    }

    /// <summary>
    /// Determines if s3 is formed by interleaving s1 and s2.
    /// Uses DP with O(s2.Length) extra space.
    /// </summary>
    public bool IsInterleave(string s1, string s2, string s3)
    {
        if (s1.Length + s2.Length != s3.Length)
        {
            return false;
        }

        int m = s1.Length;
        int n = s2.Length;

        // dp[j] = can we form prefix of s3 of length i+j using
        // first i chars of s1 and first j chars of s2
        bool[] dp = new bool[n + 1];

        dp[0] = true;

        for (int j = 1; j <= n; j++)
        {
            dp[j] = dp[j - 1] && s2[j - 1] == s3[j - 1];
        }

        for (int i = 1; i <= m; i++)
        {
            dp[0] = dp[0] && s1[i - 1] == s3[i - 1];

            for (int j = 1; j <= n; j++)
            {
                char c = s3[i + j - 1];
                dp[j] = (dp[j] && s1[i - 1] == c) ||
                        (dp[j - 1] && s2[j - 1] == c);
            }
        }

        return dp[n];
    }
}

