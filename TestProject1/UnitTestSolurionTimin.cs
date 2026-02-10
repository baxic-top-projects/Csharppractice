using Program;
using NUnit.Framework;

namespace TestProject1
{
    public class UnitTestSolurionTimin
    {
        [Test]
        public void Test_IsHappy_HappyNumber()
        {
            SolutionTimin obj = new SolutionTimin();
            var res = obj.IsHappy(19);
            Assert.IsTrue(res);
        }

        [Test]
        public void Test_IsHappy_UnhappyNumber()
        {
            SolutionTimin obj = new SolutionTimin();
            var res = obj.IsHappy(2);
            Assert.IsFalse(res);
        }

        [Test]
        public void Test_IsHappy_MinimumHappy()
        {
            SolutionTimin obj = new SolutionTimin();
            var res = obj.IsHappy(1);
            Assert.IsTrue(res);
        }

        [Test]
        public void Test_IsHappy_LargeHappy()
        {
            SolutionTimin obj = new SolutionTimin();
            var res = obj.IsHappy(100);
            Assert.IsTrue(res);
        }
    }
}
