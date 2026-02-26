using Program;

namespace TestProject1;

public class UnitTestWeather

{
    private Program.Weather w1 = new Weather();
    private Program.Weather w2 = new Weather();
    private Program.Weather w3 = new Weather();
    
    [Test]
    public void Test_Weather()
    {
        Program.Weather computer = new Weather();
        computer.GetTemperature(25);
        computer.IntToBinary(10);
    }
}