using Program;

namespace TestProject1;

public class UnitTestSolutionRusova
{
    [Test]
    public void Test_ConvertBST()
    {
        SolutionRusova root = new SolutionRusova(41);
        root.right = new SolutionRusova(64);
        root.left.left = new SolutionRusova(0);
        root.left.right = new SolutionRusova(209);
        root.right.left = new SolutionRusova(85);
        root.right.right = new SolutionRusova(764);
        root.left.right.right = new SolutionRusova(32);
        root.right.right.right = new SolutionRusova(86);
    }
}