using Program;
namespace TestProject1;

public class Jobs
{
    [Test]
    public void Test_Cooker()
    {
        Program.Jobs cooker = new Cooker();
        var res = cooker.Works();
        Assert.AreEqual("Cooker", res);
    }
}    
