namespace TestProject1;

public class UnitTestSolutionGorbulya
{

    [Test]
    public class SolutionGorbulyaTests
    {
        [Test]
        public void Reverse_Tests()
        {
            var solver = new SolutionGorbulya();
        
            Assert.AreEqual(321, solver.Reverse(123));
            Assert.AreEqual(-321, solver.Reverse(-123));
            Assert.AreEqual(21, solver.Reverse(120));
            Assert.AreEqual(0, solver.Reverse(0));
            Assert.AreEqual(0, solver.Reverse(1534236469));
            Assert.AreEqual(0, solver.Reverse(2147483647));
            Assert.AreEqual(-2143847412, solver.Reverse(-2147483412));
        }
    }