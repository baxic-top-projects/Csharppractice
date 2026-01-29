using Program;


namespace TestProject1;

public class testLamp : Lamp
{
    Lamp obj2 = new();
    
    [Test]
    public void Test_Lamp()
    {
        testLamp gar = new testLamp();
        gar.Stand();
    }
}