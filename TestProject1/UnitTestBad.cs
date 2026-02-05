using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using Program;
namespace TestProject1;

public class UnitTestBad
{
    [Test]
    public void Test_Cooker()
    {
        Program.Jobs cooker = new Cooker();
        var res = cooker.Works();
        Assert.AreEqual("Cooker", res);
    }

    [Test]
    public void Test_Cooker2()
    {
        var cooker = new Cooker();
        var res = cooker.MyAtoi("sfa");
        Assert.AreEqual(6, res);
    }
}


