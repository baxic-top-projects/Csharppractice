using Program;
namespace TestProject1;

public class UnitTestSolution   
{
    [Test]
    public void Test()
    {
        Solution solution = new Solution();
        int[] nums = [ 2,7,11,15 ];
        int target = 9; 
        int[] res = solution.TwoSum(nums, target);
        Assert.AreEqual(res[0],0);
        Assert.AreEqual(res[1],1);
        
    }
    [Test]
    public void TestSolution2()
    {
        Solution2 solution2 = new Solution2();
        string proba = "asfsa";
        int  res = solution2.RomanToInt(proba);
        Assert.AreEqual(res, -1);
        
    }
}