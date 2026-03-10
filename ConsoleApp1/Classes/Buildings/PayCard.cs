using System;
using System.Collections.Generic;

public class Solution
{
    public int LengthOfLongestSubstring(string s)
    {
        HashSet<char> charSet = new HashSet<char>();
        int left = 0, maxLength = 0;

        for (int right = 0; right < s.Length; right++)
        {
            // If we encounter a duplicate character, shrink the window from the left
            while (charSet.Contains(s[right]))
            {
                charSet.Remove(s[left]);
                left++;
            }

            // Add the current character to the set
            charSet.Add(s[right]);

            // Update the maximum length found
            maxLength = Math.Max(maxLength, right - left + 1);
        }

        return maxLength;
    }
}

class PayCard
{
    static void Main(string[] args)
    {
        Solution solution = new Solution();

        // Test cases
        Console.WriteLine(solution.LengthOfLongestSubstring("abcabcbb")); // Output: 3
        Console.WriteLine(solution.LengthOfLongestSubstring("bbbbb"));    // Output: 1
        Console.WriteLine(solution.LengthOfLongestSubstring("pwwkew"));   // Output: 3
        Console.WriteLine(solution.LengthOfLongestSubstring(""));         // Output: 0
        Console.WriteLine(solution.LengthOfLongestSubstring("a"));        // Output: 1
    }
}