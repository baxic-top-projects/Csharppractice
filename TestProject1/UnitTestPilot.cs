using Program;
namespace TestProject1;

public class UnitTestPilot
{
    [Test]
    public void Test_Pilot_Works()
    {
        Pilot pilot = new Program.Pilot();
        var result = pilot.Works();
        Assert.AreEqual("Pilot", result);
    }

    [Test]
    public void Test_Fibonacci_1()
    {
        var pilot = new Program.Pilot();
        var result = pilot.Fibonacci(1);
        Assert.AreEqual(1, result);
    }

    [Test]
    public void Test_Fibonacci_2()
    {
        var pilot = new Program.Pilot();
        var result = pilot.Fibonacci(2);
        Assert.AreEqual(1, result);
    }

    [Test]
    public void Test_Fibonacci_3()
    {
        var pilot = new Program.Pilot();
        var result = pilot.Fibonacci(3);
        Assert.AreEqual(2, result);
    }

    [Test]
    public void Test_Fibonacci_4()
    {
        var pilot = new Program.Pilot();
        var result = pilot.Fibonacci(4);
        Assert.AreEqual(3, result);
    }

    [Test]
    public void Test_Fibonacci_5()
    {
        var pilot = new Program.Pilot();
        var result = pilot.Fibonacci(5);
        Assert.AreEqual(5, result);
    }

    [Test]
    public void Test_Fibonacci_6()
    {
        var pilot = new Program.Pilot();
        var result = pilot.Fibonacci(6);
        Assert.AreEqual(8, result);
    }

    [Test]
    public void Test_Fibonacci_7()
    {
        var pilot = new Program.Pilot();
        var result = pilot.Fibonacci(7);
        Assert.AreEqual(13, result);
    }

    [Test]
    public void Test_Fibonacci_8()
    {
        var pilot = new Program.Pilot();
        var result = pilot.Fibonacci(8);
        Assert.AreEqual(21, result);
    }

    [Test]
    public void Test_Fibonacci_9()
    {
        var pilot = new Program.Pilot();
        var result = pilot.Fibonacci(9);
        Assert.AreEqual(34, result);
    }

    [Test]
    public void Test_Fibonacci_10()
    {
        var pilot = new Program.Pilot();
        var result = pilot.Fibonacci(10);
        Assert.AreEqual(55, result);
    }
}