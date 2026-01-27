using Program;
namespace TestProject1;

public class     UnitTestNizam
{
    
    [Test]
    public void Test_Nizam()
    {
        Student gar = new Nizam();
        var a = Nizam.Run();
        Assert.AreEqual("a", a);
        
    }
}