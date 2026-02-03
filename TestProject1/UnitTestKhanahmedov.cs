using System;

namespace TestProject1
{
    public class SolutionKhanahmedov
    {
        public void NextPermutation(int[] nums)
        {
            if (nums == null || nums.Length <= 1) return;

            int n = nums.Length;
            int i = n - 2;

            while (i >= 0 && nums[i] >= nums[i + 1]) i--;

            if (i >= 0)
            {
                int j = n - 1;
                while (j >= 0 && nums[j] <= nums[i]) j--;
                Swap(nums, i, j);
            }

            Reverse(nums, i + 1, n - 1);
        }

        private void Swap(int[] nums, int i, int j)
        {
            int temp = nums[i];
            nums[i] = nums[j];
            nums[j] = temp;
        }

        private void Reverse(int[] nums, int start, int end)
        {
            while (start < end)
            {
                Swap(nums, start, end);
                start++;
                end--;
            }
        }
    }

    [TestFixture]
    public class UnitTestKhanahmedov
    {
        [Test]
        public void TestAllPermutations()
        {
            SolutionKhanahmedov sol = new SolutionKhanahmedov();

            Check(sol, new int[] { 1, 2, 3 }, new int[] { 1, 3, 2 });
            Check(sol, new int[] { 3, 2, 1 }, new int[] { 1, 2, 3 });
            Check(sol, new int[] { 1, 1, 5 }, new int[] { 1, 5, 1 });
            Check(sol, new int[] { 1, 3, 2 }, new int[] { 2, 1, 3 });
            Check(sol, new int[] { 2, 3, 1 }, new int[] { 3, 1, 2 });
            Check(sol, new int[] { 1 }, new int[] { 1 });
        }

        private void Check(SolutionKhanahmedov sol, int[] input, int[] expected)
        {
            sol.NextPermutation(input);
            CollectionAssert.AreEqual(expected, input);
        }
    }
}