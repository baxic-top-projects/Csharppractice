using Program;

namespace TestProject1;

public class UnitTestSolutionOgorodnov
{
    [Test]
    public void Test1()
    {
        Calculator  sol = new Calculator();
        sol.PlusOne(new[] { 1, 5, 3 });
    }
}
