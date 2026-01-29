using Program;
using Program.Classes;

namespace TestProject1;

public class UnitTestSolution   
{
    [Test]
    public void Test_Klochkov()
    {
        SolutionKlochkov klochkov = new SolutionKlochkov();
        Assert.AreEqual("IV",klochkov.IntToRoman(4));
        Klochkov kl =  new Klochkov();
    }
}