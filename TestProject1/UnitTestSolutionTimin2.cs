using Program;
using NUnit.Framework;

namespace TestProject1
{
    public class UnitTestSolutionClimbStairs
    {
        [Test]
        public void Test_ClimbStairs_OneStep()
        {
            var sut = new SolutionTimin2();
            Assert.AreEqual(1, sut.ClimbStairs(1));
        }

        [Test]
        public void Test_ClimbStairs_TwoSteps()
        {
            var sut = new SolutionTimin2();
            Assert.AreEqual(2, sut.ClimbStairs(2));
        }

        [Test]
        public void Test_ClimbStairs_ThreeSteps()
        {
            var sut = new SolutionTimin2();
            Assert.AreEqual(3, sut.ClimbStairs(3));
        }

        [Test]
        public void Test_ClimbStairs_LargerInput()
        {
            var sut = new SolutionTimin2();
            Assert.AreEqual(89, sut.ClimbStairs(10));
        }
    }
}