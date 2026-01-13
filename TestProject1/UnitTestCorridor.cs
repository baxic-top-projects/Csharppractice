using Program;

namespace TestProject1;

public class UnitTestCorridor

{
    private Program.Object htp = new Table();
    private Program.Object htp3 = new Table();
    private Program.Object htp5 = new Table();
    
    [Test]
    public void Test_Corridor()
    {
        Program.Corridor computer = new Corridor();
        computer.Exist();
    }
}