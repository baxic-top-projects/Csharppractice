using NUnit.Framework;
using Program;

namespace TestProject1;

public class UnitTestPhone
{
    [Test]
    public void Stand_ShouldReturnZero()
    {
        var phone = new Phone();
        int result = phone.Stand();
        Assert.AreEqual(0, result);
    }

    [Test]
    public void IsInterleave_Example1_ReturnsTrue()
    {
        string s1 = "aabcc";
        string s2 = "dbbca";
        string s3 = "aadbbcbcac";

        var phone = new Phone();
        bool result = phone.IsInterleave(s1, s2, s3);

        Assert.IsTrue(result);
    }

    [Test]
    public void IsInterleave_Example2_ReturnsFalse()
    {
        string s1 = "aabcc";
        string s2 = "dbbca";
        string s3 = "aadbbbaccc";

        var phone = new Phone();
        bool result = phone.IsInterleave(s1, s2, s3);

        Assert.IsFalse(result);
    }

    [Test]
    public void IsInterleave_EmptyStrings_ReturnsTrue()
    {
        string s1 = "";
        string s2 = "";
        string s3 = "";

        var phone = new Phone();
        bool result = phone.IsInterleave(s1, s2, s3);

        Assert.IsTrue(result);
    }
}

