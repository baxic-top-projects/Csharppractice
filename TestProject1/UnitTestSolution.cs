using Program;

namespace TestProject1;

public class UnitTestSolution   
{
    [Test]
    public void Test_Klochkov()
    {
        Corridor klochkov = new Corridor();
        Assert.AreEqual("IV",klochkov.IntToRoman(4));
        Klochkov kl =  new Klochkov();
    }
}