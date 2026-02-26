using Program;

namespace TestProject1;

public class UnitTestCar

{
    private Program.Car car1 = new Car();
    private Program.Car car2 = new Car();
    private Program.Car car3 = new Car();
    
    [Test]
    public void Test_Car()
    {
        Program.Car computer = new Car();
        computer.StartEngine();
        computer.IntToRoman(42);
    }
}