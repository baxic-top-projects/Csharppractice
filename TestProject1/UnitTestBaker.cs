using Program;
namespace TestProject1;

public class UnitTestBaker
{
    [Test]
    public void Test_Baker_Works()
    {
        Baker baker = new Program.Baker();
        var result = baker.Works();
        Assert.AreEqual("Baker", result);
    }

    [Test]
    public void Test_IsValid_EmptyString()
    {
        var baker = new Program.Baker();
        var result = baker.IsValid("");
        Assert.IsFalse(result);
    }

    [Test]
    public void Test_IsValid_SingleOpenBracket()
    {
        var baker = new Program.Baker();
        var result = baker.IsValid("(");
        Assert.IsFalse(result);
    }

    [Test]
    public void Test_IsValid_SingleCloseBracket()
    {
        var baker = new Program.Baker();
        var result = baker.IsValid(")");
        Assert.IsFalse(result);
    }

    [Test]
    public void Test_IsValid_SimpleValid()
    {
        var baker = new Program.Baker();
        var result = baker.IsValid("()");
        Assert.IsTrue(result);
    }

    [Test]
    public void Test_IsValid_SimpleValid2()
    {
        var baker = new Program.Baker();
        var result = baker.IsValid("[]");
        Assert.IsTrue(result);
    }

    [Test]
    public void Test_IsValid_SimpleValid3()
    {
        var baker = new Program.Baker();
        var result = baker.IsValid("{}");
        Assert.IsTrue(result);
    }

    [Test]
    public void Test_IsValid_MultipleValid()
    {
        var baker = new Program.Baker();
        var result = baker.IsValid("()[]{}");
        Assert.IsTrue(result);
    }

    [Test]
    public void Test_IsValid_NestedValid()
    {
        var baker = new Program.Baker();
        var result = baker.IsValid("([{}])");
        Assert.IsTrue(result);
    }

    [Test]
    public void Test_IsValid_MixedInvalid()
    {
        var baker = new Program.Baker();
        var result = baker.IsValid("(]");
        Assert.IsFalse(result);
    }

    [Test]
    public void Test_IsValid_MixedInvalid2()
    {
        var baker = new Program.Baker();
        var result = baker.IsValid("([)]");
        Assert.IsFalse(result);
    }

    [Test]
    public void Test_IsValid_Unclosed()
    {
        var baker = new Program.Baker();
        var result = baker.IsValid("((()");
        Assert.IsFalse(result);
    }

    [Test]
    public void Test_IsValid_ExtraClose()
    {
        var baker = new Program.Baker();
        var result = baker.IsValid("())");
        Assert.IsFalse(result);
    }

    [Test]
    public void Test_IsValid_LongValid()
    {
        var baker = new Program.Baker();
        var result = baker.IsValid("{{}[][[[]]]}");
        Assert.IsTrue(result);
    }

    [Test]
    public void Test_IsValid_NullString()
    {
        var baker = new Program.Baker();
        var result = baker.IsValid(null);
        Assert.IsFalse(result);
    }
}