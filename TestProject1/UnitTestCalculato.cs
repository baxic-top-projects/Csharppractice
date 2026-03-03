using Program;

namespace TestProject1;

public class UnitTestCalculato

{
    private Program.Calculato calc1 = new Calculato();
    private Program.Calculato calc2 = new Calculato();
    private Program.Calculato calc3 = new Calculato();
    
    [Test]
    public void Test_Calculator()
    {
        Program.Calculato computer = new Calculato();
        computer.Add(5, 3);
        computer.IntToHex(255);
    }
}