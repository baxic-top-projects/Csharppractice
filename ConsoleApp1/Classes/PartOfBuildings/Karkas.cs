using System;
using System.Collections.Generic;

namespace Program
{
    public class Karkas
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
}