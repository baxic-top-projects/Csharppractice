using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using Program;
namespace TestProject1;

public class Objects
{
    [Test]
    public void Test_Computer()
    {
        Program.Object computer = new Computer();
        computer.Stand();
    }
    [Test]
    public void Test_Table()
    {
        Program.Object table = new Table();
        table.Stand();
    }
    [Test]
    public void Test_Chair()
    {
        Program.Object chair = new Chair();
        var c = chair.Stand();
        Assert.AreEqual(0, c);
    }
    
    [Test]
    public void Test_Lap()
    {
        Program.Object computer = new Computer();
        computer.Stand();
    }
    [Test]
    public void Test_Chair1()
    {
        Program.Object chair1 = new Chair();
        chair1.Stand();
    }
    [Test]
    public void Test_Table1()
    {
        Program.Object table1 = new Table();
        table1.Stand();
    }

    [Test]
    public void Test_Lamp()
    {
        Program.Object lamp = new Lamp();
        lamp.Stand();
    }
    [Test]
    public void Test_Lamp1()
    {
        Program.Object lamp1 = new Lamp();
        lamp1.Stand();
    }
}


