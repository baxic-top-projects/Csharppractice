class PHeadPhones
{
    static void Main(string[] args)
    {
        Solution solution = new Solution();

        string input1 = "babad";
        string result1 = solution.LongestPalindrome(input1);
        Console.WriteLine($"Input: {input1}, Longest Palindromic Substring: {result1}");

        string input2 = "cbbd";
        string result2 = solution.LongestPalindrome(input2);
        Console.WriteLine($"Input: {input2}, Longest Palindromic Substring: {result2}");
    }
}