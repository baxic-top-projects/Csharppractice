using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using Program;
namespace TestProject1;

public class Items
{
    [Test]
    public void Test_Pen()
    {
        Item pen = new Pen("plastic", 2, 1);
        pen.Take();
    }
    [Test]
    public void Test_Pencil()
    {
        Item pencil = new Pen("plastic", 2, 1);
        var a = pencil.Take();
        Assert.AreEqual("b", a);
    }
    [Test]
    public void Test_Pencil1()
    {
        Item pencil1 = new Pencil("plastic", 2, 1);
        var a = pencil1.Take();
        Assert.AreEqual("b", a);
    }
    [Test]
    public void Test_Pen1()
    {
        Item pen = new Pen("plastic", 2, 1);
        var a = pen.Take();
        Assert.AreEqual("b", a);
    }

    [Test]
    public void Test_Sofa()
    {
        Item sofa = new Sofa("plastic", 2, 1);
        var a1 = sofa.Take();
        Assert.AreEqual("d", a1);
    }
    
}


