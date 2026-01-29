using Program;
namespace TestProject1;

public class UnitTestNizam
{
    [Test]
    public void Test_Nizam_Run()
    {
        Student student = new Nizam();
        string result = student.Run();
        Assert.AreEqual("Running", result);
    }

    [Test]
    public void Test_Nizam_RomanToInt()
    {
        Nizam nizam = new Nizam();
        int result = nizam.RomanToInt("IV");
        Assert.AreEqual(4, result);
    }

    [Test]
    public void Test_Nizam_FourSum()
    {
        Nizam nizam = new Nizam();
        var result = nizam.FourSum(new int[] {1, 0, -1, 0, -2, 2}, 0);
        Assert.AreEqual(3, result.Count);
    }
};