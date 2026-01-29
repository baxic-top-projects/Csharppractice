using Program;

namespace TestProject1;

public class UnitTestSolutionOgorodnov
{
    [Test]
    public void Test1()
    {
        SolutionOgorodnov  sol = new SolutionOgorodnov();
        sol.PlusOne(new[] { 1, 5, 3 });
    }
}