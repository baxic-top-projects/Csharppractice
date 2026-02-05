using Program;

namespace TestProject1;

public class UnitTestSolutionRusova
{
    [Test]
    public void MyAtoi_ShouldHandleAllExamples()
    {
        var vika = new Vika();
        Assert.AreEqual(42, vika.MyAtoi("42"));
        Assert.AreEqual(-42, vika.MyAtoi(" vi-042"));
        Assert.AreEqual(1337, vika.MyAtoi("1337c0d3"));
        Assert.AreEqual(0, vika.MyAtoi("0-1"));
        Assert.AreEqual(0, vika.MyAtoi("words and 987"));
    }
}