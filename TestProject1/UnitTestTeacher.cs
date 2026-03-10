using Program;

namespace TestProject1;

public class UnitTestTeacher
{
    [Test]
    public void Test_Teacher_Works()
    {
        Teacher teacher = new Program.Teacher();
        var result = teacher.Works();
        Assert.AreEqual("Teacher", result);
    }

    [Test]
    public void Test_RomanToInt_I()
    {
        var teacher = new Program.Teacher();
        int result = teacher.RomanToInt("I");
        Assert.AreEqual(1, result);
    }

    [Test]
    public void Test_RomanToInt_V()
    {
        var teacher = new Program.Teacher();
        int result = teacher.RomanToInt("V");
        Assert.AreEqual(5, result);
    }

    [Test]
    public void Test_RomanToInt_X()
    {
        var teacher = new Program.Teacher();
        int result = teacher.RomanToInt("X");
        Assert.AreEqual(10, result);
    }

    [Test]
    public void Test_RomanToInt_II()
    {
        var teacher = new Program.Teacher();
        int result = teacher.RomanToInt("II");
        Assert.AreEqual(2, result);
    }

    [Test]
    public void Test_RomanToInt_IV()
    {
        var teacher = new Program.Teacher();
        int result = teacher.RomanToInt("IV");
        Assert.AreEqual(4, result);
    }

    [Test]
    public void Test_RomanToInt_IX()
    {
        var teacher = new Program.Teacher();
        int result = teacher.RomanToInt("IX");
        Assert.AreEqual(9, result);
    }

    [Test]
    public void Test_RomanToInt_XL()
    {
        var teacher = new Program.Teacher();
        int result = teacher.RomanToInt("XL");
        Assert.AreEqual(40, result);
    }

    [Test]
    public void Test_RomanToInt_XC()
    {
        var teacher = new Program.Teacher();
        int result = teacher.RomanToInt("XC");
        Assert.AreEqual(90, result);
    }

    [Test]
    public void Test_RomanToInt_CD()
    {
        var teacher = new Program.Teacher();
        int result = teacher.RomanToInt("CD");
        Assert.AreEqual(400, result);
    }

    [Test]
    public void Test_RomanToInt_CM()
    {
        var teacher = new Program.Teacher();
        int result = teacher.RomanToInt("CM");
        Assert.AreEqual(900, result);
    }

    [Test]
    public void Test_RomanToInt_LVIII()
    {
        var teacher = new Program.Teacher();
        int result = teacher.RomanToInt("LVIII");
        Assert.AreEqual(58, result);
    }

    [Test]
    public void Test_RomanToInt_MCMXCIV()
    {
        var teacher = new Program.Teacher();
        int result = teacher.RomanToInt("MCMXCIV");
        Assert.AreEqual(1994, result);
    }

    [Test]
    public void Test_RomanToInt_MMMCMXCIX()
    {
        var teacher = new Program.Teacher();
        int result = teacher.RomanToInt("MMMCMXCIX");
        Assert.AreEqual(3999, result);
    }

    [Test]
    public void Test_RomanToInt_EmptyString()
    {
        var teacher = new Program.Teacher();
        int result = teacher.RomanToInt("");
        Assert.AreEqual(0, result);
    }

    [Test]
    public void Test_RomanToInt_NullString()
    {
        var teacher = new Program.Teacher();
        int result = teacher.RomanToInt(null);
        Assert.AreEqual(0, result);
    }

    [Test]
    public void Test_RomanToInt_Lowercase()
    {
        var teacher = new Program.Teacher();
        int result = teacher.RomanToInt("xiv");
        Assert.AreEqual(14, result);
    }
}