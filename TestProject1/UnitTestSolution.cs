using Program;
using Program.Classes;

namespace TestProject1;

public class UnitTestSolution   
{
    [Test]
    public void Klochkov()
    {
        SolutionKlochkov klochkov = new SolutionKlochkov();
        Console.WriteLine(klochkov.IntToRoman(4));
        Console.WriteLine(klochkov.IntToRoman(101));
        Console.WriteLine(klochkov.IntToRoman(12));
    }
}