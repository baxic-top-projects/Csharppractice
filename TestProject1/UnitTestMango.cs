using Program;

namespace TestProject1;

public class UnitTestMango : Mango
{
    [Test]
    public void Test_Mango()
    {
        Mango frukt =  new Mango();
        var frut = frukt.Size(9);
        Assert.AreEqual(true, frut);
    }

    [Test]
    public void Test_Runner()
    {
        Mango frukt = new Mango();
        frukt.Run();
    }
    
}