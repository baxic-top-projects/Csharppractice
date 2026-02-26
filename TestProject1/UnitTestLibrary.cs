using Program;

namespace TestProject1;

public class UnitTestLibrary
{
    private Program.Library lib1 = new Library();
    private Program.Library lib2 = new Library();
    private Program.Library lib3 = new Library();
    
    [Test]
    public void Test_Library()
    {
        Program.Library computer = new Library();
        computer.AddBook("Test Book");
        computer.ListAllBooks();
        computer.IntToBinary(5);
    }
}