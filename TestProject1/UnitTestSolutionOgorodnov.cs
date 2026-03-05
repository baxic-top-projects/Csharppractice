using Program;

namespace TestProject1;

public class UnitTestSolutionOgorodnov
{
    [Test]
    public void Test1()
    {
        SolutionOgorodnov2 sol = new SolutionOgorodnov2();
        double result = sol.MyPow(2.00000, 10);
        Assert.AreEqual(1024.00000, result);
    }
}

