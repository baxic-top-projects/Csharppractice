using Program;
namespace Test.bad;

public class jobs
{
    [Test]
    public void Test_Cooker()
    {
        Program.Job cooker = new Cooker();
        cooker.works();
    }
}    
