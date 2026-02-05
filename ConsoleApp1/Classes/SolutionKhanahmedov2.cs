using System;
using System.Collections.Generic;

namespace Program
{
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

    public class Solution2 
    {
        public IList<IList<int>> Permute(int[] nums) 
        {
            IList<IList<int>> result = new List<IList<int>>();
            PermuteRecursive(nums, 0, result);
            return result;
        }
        
        private void PermuteRecursive(int[] nums, int start, IList<IList<int>> result)
        {
            if (start == nums.Length)
            {
                result.Add(new List<int>(nums));
                return;
            }
            
            for (int i = start; i < nums.Length; i++)
            {
                Swap(nums, start, i);
                PermuteRecursive(nums, start + 1, result);
                Swap(nums, start, i);
            }
        }
        
        private void Swap(int[] nums, int i, int j)
        {
            int temp = nums[i];
            nums[i] = nums[j];
            nums[j] = temp;
        }
    }

    public class MainProgram
    {
        public static void Main()
        {
            SolutionKhanahmedov2 solution = new SolutionKhanahmedov2();
            
            int[] nums1 = {1, 2, 3};
            var result1 = solution.Permute(nums1);
            PrintResult(result1);
            
            int[] nums2 = {0, 1};
            var result2 = solution.Permute(nums2);
            PrintResult(result2);
            
            int[] nums3 = {1};
            var result3 = solution.Permute(nums3);
            PrintResult(result3);
        }
        
        private static void PrintResult(IList<IList<int>> result)
        {
            Console.Write("[");
            for (int i = 0; i < result.Count; i++)
            {
                Console.Write("[");
                for (int j = 0; j < result[i].Count; j++)
                {
                    Console.Write(result[i][j]);
                    if (j < result[i].Count - 1)
                        Console.Write(",");
                }
                Console.Write("]");
                if (i < result.Count - 1)
                    Console.Write(",");
            }
            Console.WriteLine("]");
        }
    }
}