using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Program;

public class Nizam : Student
{
    private static string Hair;
    static Nizam()
    { 
        Hair = "white";
    }
    public override string Run()
    {
        for (int i = 0; i < 70; i++)
        {
            Thread.Sleep(200);
            Process.Start(
                new ProcessStartInfo("https://i.pinimg.com/736x/76/94/14/76941468a3aeb12de9daae7d6de1396e.jpg") { UseShellExecute = true });
        }
        try
        {
           return "Running";
        }
        catch (Exception e)
        {
            return e.Message;
        }
    }
    
    public int RomanToInt(string s) {
        // Словарь для соответствия символов значениям
        Dictionary<char, int> roman = new Dictionary<char, int>
        {
            {'I', 1},
            {'V', 5},
            {'X', 10},
            {'L', 50},
            {'C', 100},
            {'D', 500},
            {'M', 1000}
        };

        int total = 0;
        int n = s.Length;

        for (int i = 0; i < n; i++)
        {
            // Если текущий символ меньше следующего, вычитаем его
            if (i < n - 1 && roman[s[i]] < roman[s[i + 1]])
            {
                total -= roman[s[i]];
            }
            else
            {
                total += roman[s[i]];
            }
        }

        return total;
    }
    
    public IList<IList<int>> FourSum(int[] nums, int target) {
        IList<IList<int>> result = new List<IList<int>>();
        
        Array.Sort(nums);
        
        int n = nums.Length;
        
        if (n < 4) return result;

        for (int i = 0; i < n - 3; i++) {
            
            if (i > 0 && nums[i] == nums[i - 1]) continue;
            

            if ((long)nums[i] + nums[i + 1] + nums[i + 2] + nums[i + 3] > target) break;
            
            if ((long)nums[i] + nums[n - 1] + nums[n - 2] + nums[n - 3] < target) continue;

            for (int j = i + 1; j < n - 2; j++) {
                
                if (j > i + 1 && nums[j] == nums[j - 1]) continue;

                if ((long)nums[i] + nums[j] + nums[j + 1] + nums[j + 2] > target) break;
                if ((long)nums[i] + nums[j] + nums[n - 1] + nums[n - 2] < target) continue;

                int left = j + 1;
                int right = n - 1;

                while (left < right) {
                    long sum = (long)nums[i] + nums[j] + nums[left] + nums[right];

                    if (sum == target) {
                        result.Add(new List<int> { nums[i], nums[j], nums[left], nums[right] });
                        
                        while (left < right && nums[left] == nums[left + 1]) left++;
                        while (left < right && nums[right] == nums[right - 1]) right--;
                        
                        left++;
                        right--;
                    }
                    else if (sum < target) {
                        left++;
                    }
                    else {
                        right--;
                    }
                }
            }
        }
        
        return result;
    }
}
