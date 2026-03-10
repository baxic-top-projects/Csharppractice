

namespace SubstringTests
{

    public class SolutionTests
    {
        private Solution solution;

        [Test]
        public void Setup()
        {
            solution = new Solution();
        }

        [Test]
        public void TestLengthOfLongestSubstring_WithDuplicates()
        {
            Assert.AreEqual(3, solution.LengthOfLongestSubstring("abcabcbb"));
            Assert.AreEqual(1, solution.LengthOfLongestSubstring("bbbbb"));
            Assert.AreEqual(3, solution.LengthOfLongestSubstring("pwwkew"));
        }

        [Test]
        public void TestLengthOfLongestSubstring_EmptyAndSingleCharacter()
        {
            Assert.AreEqual(0, solution.LengthOfLongestSubstring(""));
            Assert.AreEqual(1, solution.LengthOfLongestSubstring("a"));
            Assert.AreEqual(1, solution.LengthOfLongestSubstring("z"));
        }

        [Test]
        public void TestLengthOfLongestSubstring_NonDuplicateCharacters()
        {
            Assert.AreEqual(5, solution.LengthOfLongestSubstring("abcde"));
            Assert.AreEqual(6, solution.LengthOfLongestSubstring("abcdef"));
        }

        [Test]
        public void TestLengthOfLongestSubstring_SpecialCharacters()
        {
            Assert.AreEqual(4, solution.LengthOfLongestSubstring("!@#$%^^&*()"));
            Assert.AreEqual(5, solution.LengthOfLongestSubstring("a!b@c#d$e%f^g"));
        }
    }
}