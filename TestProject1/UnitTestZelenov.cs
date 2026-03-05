using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using Program;
namespace TestProject1;
public class UnitTestZelenov
{
    [Test]
    public void Test_Constructor_InitializesProperties()
    {
        var obj0 = "test0";
        var student = new Zelenov(obj0);
        Assert.AreEqual(obj0, student.obj0);
    }
    [Test]
    public void RunShouldReturnExpectedString()
    {
        var student = new Zelenov("test0");
        var result = student.Run();
        Assert.AreEqual("jj", result);
    }
}


