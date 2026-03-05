namespace Program;

public class Teacher : Jobs
{
    public override string Works()
    {
        return "Teacher";
    }
    
    public class Solution {
        public int SingleNumber(int[] nums) {
            int ones = 0, twos = 0;
        
            foreach (int num in nums) {
                ones = (ones ^ num) & ~twos;
                twos = (twos ^ num) & ~ones;
            }
        
            return ones;
        }
    }
}