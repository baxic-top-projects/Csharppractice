using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using Program;
using System.Diagnostics;
using System.Net;
using Program;


namespace TestProject1;

public class UnitTestProba
{
    [Test]
    public void Test_Calculator()
    {
        Calculator.Add(5 , 3);
    }
    [Test]
    public void Moscow()
    {
        Moscow gorod =  new Moscow();
        var flag =  gorod.Exists(4);
        Assert.AreEqual(true, flag);
    }
}


