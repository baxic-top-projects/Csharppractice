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
    [Test]
    public void AnswerShouldPrintCorrectMessageWhenNameIsGeorg([Values("Georg", "Other")] string name)
    {
        var student = new Zelenov("test0");
        student.Name = name;
        using (var sw = new System.IO.StringWriter())
        {
            Console.SetOut(sw);
            student.Answer();
            if (name == "Georg")
            {
                Assert.IsTrue(sw.ToString().Contains("Am real Georg 1000%"));
            }
            else
            {
                Assert.IsTrue(string.IsNullOrEmpty(sw.ToString()));
            }
        }
    }
}


