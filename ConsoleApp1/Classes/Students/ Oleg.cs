using System;
using System.Collections.Generic;

namespace Program;
public class Oleg {
    public IList<IList<int>> SubsetsWithDup(int[] nums) {
        IList<IList<int>> result = new List<IList<int>>();
        
        Array.Sort(nums);
        
        Backtrack(nums, 0, new List<int>(), result);
        return result;
    }

    private void Backtrack(int[] nums, int start, List<int> current, IList<IList<int>> result) {
        
        result.Add(new List<int>(current));

        for (int i = start; i < nums.Length; i++) {
            
            if (i > start && nums[i] == nums[i - 1]) {
                continue;
            }

            current.Add(nums[i]); // "Берем" число
            Backtrack(nums, i + 1, current, result); 
            current.RemoveAt(current.Count - 1); // 
        }
    }
}