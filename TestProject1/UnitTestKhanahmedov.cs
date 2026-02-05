using System;
using System.Collections.Generic;
using NUnit.Framework;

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

    public class SolutionKhanahmedov2
    {
        public IList<IList<int>> Permute(int[] nums) 
        {
            IList<IList<int>> result = new List<IList<int>>();
            List<int> currentPermutation = new List<int>();
            bool[] used = new bool[nums.Length];
            
            Backtrack(nums, currentPermutation, used, result);
            
            return result;
        }
        
        private void Backtrack(int[] nums, List<int> currentPermutation, bool[] used, IList<IList<int>> result)
        {
            if (currentPermutation.Count == nums.Length)
            {
                result.Add(new List<int>(currentPermutation));
                return;
            }
            
            for (int i = 0; i < nums.Length; i++)
            {
                if (used[i])
                    continue;
                
                currentPermutation.Add(nums[i]);
                used[i] = true;
                
                Backtrack(nums, currentPermutation, used, result);
                
                currentPermutation.RemoveAt(currentPermutation.Count - 1);
                used[i] = false;
            }
        }
    }

    [TestFixture]
    public class UnitTestKhanahmedov
    {
        [Test]
        public void TestNextPermutation()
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

        [Test]
        public void TestAllPermutations()
        {
            SolutionKhanahmedov2 sol = new SolutionKhanahmedov2();

            CheckPermute(sol, new int[] { 1, 2, 3 }, new int[][] 
            {
                new int[] { 1, 2, 3 },
                new int[] { 1, 3, 2 },
                new int[] { 2, 1, 3 },
                new int[] { 2, 3, 1 },
                new int[] { 3, 1, 2 },
                new int[] { 3, 2, 1 }
            });

            CheckPermute(sol, new int[] { 0, 1 }, new int[][] 
            {
                new int[] { 0, 1 },
                new int[] { 1, 0 }
            });

            CheckPermute(sol, new int[] { 1 }, new int[][] 
            {
                new int[] { 1 }
            });
        }

        [Test]
        public void TestPermutationsCount()
        {
            SolutionKhanahmedov2 sol = new SolutionKhanahmedov2();

            Assert.AreEqual(6, sol.Permute(new int[] { 1, 2, 3 }).Count);
            Assert.AreEqual(2, sol.Permute(new int[] { 0, 1 }).Count);
            Assert.AreEqual(1, sol.Permute(new int[] { 1 }).Count);
            Assert.AreEqual(24, sol.Permute(new int[] { 1, 2, 3, 4 }).Count);
        }

        [Test]
        public void TestPermutationsContainsAllElements()
        {
            SolutionKhanahmedov2 sol = new SolutionKhanahmedov2();
            int[] nums = { 5, 7, 9 };
            var result = sol.Permute(nums);

            foreach (var perm in result)
            {
                Assert.AreEqual(nums.Length, perm.Count);
                foreach (int num in nums)
                {
                    Assert.IsTrue(perm.Contains(num));
                }
            }
        }

        private void CheckPermute(SolutionKhanahmedov2 sol, int[] input, int[][] expected)
        {
            var result = sol.Permute(input);
            
            Assert.AreEqual(expected.Length, result.Count);
            
            foreach (var expectedPerm in expected)
            {
                bool found = false;
                foreach (var resultPerm in result)
                {
                    if (AreEqual(expectedPerm, resultPerm))
                    {
                        found = true;
                        break;
                    }
                }
                Assert.IsTrue(found, $"Permutation [{string.Join(",", expectedPerm)}] not found");
            }
        }

        private bool AreEqual(int[] arr, IList<int> list)
        {
            if (arr.Length != list.Count) return false;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] != list[i]) return false;
            }
            return true;
        }
    }
}