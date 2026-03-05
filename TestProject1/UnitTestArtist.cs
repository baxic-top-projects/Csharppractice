using Program;
namespace TestProject1;

public class UnitTestArtist
{
    [Test]
    public void Test_Artist_Works()
    {
        Artist artist = new ();
        var result = artist.Works();
        Assert.AreEqual("Artist", result);
    }

    [Test]
    public void Test_ReverseInteger_123()
    {
        var artist = new Program.Artist();
        var result = artist.ReverseInteger(123);
        Assert.AreEqual(321, result);
    }

    [Test]
    public void Test_ReverseInteger_Negative123()
    {
        var artist = new Program.Artist();
        var result = artist.ReverseInteger(-123);
        Assert.AreEqual(-321, result);
    }

    [Test]
    public void Test_ReverseInteger_120()
    {
        var artist = new Program.Artist();
        var result = artist.ReverseInteger(120);
        Assert.AreEqual(21, result);
    }

    [Test]
    public void Test_ReverseInteger_0()
    {
        var artist = new Program.Artist();
        var result = artist.ReverseInteger(0);
        Assert.AreEqual(0, result);
    }

    [Test]
    public void Test_ReverseInteger_5()
    {
        var artist = new Program.Artist();
        var result = artist.ReverseInteger(5);
        Assert.AreEqual(5, result);
    }

    [Test]
    public void Test_ReverseInteger_OverflowPositive()
    {
        var artist = new Program.Artist();
        var result = artist.ReverseInteger(1534236469);
        Assert.AreEqual(0, result);
    }

    [Test]
    public void Test_ReverseInteger_OverflowNegative()
    {
        var artist = new Program.Artist();
        var result = artist.ReverseInteger(-1563847412);
        Assert.AreEqual(0, result);
    }

    [Test]
    public void Test_ReverseInteger_MaxInt()
    {
        var artist = new Program.Artist();
        var result = artist.ReverseInteger(2147483647);
        Assert.AreEqual(0, result);
    }

    [Test]
    public void Test_ReverseInteger_MinInt()
    {
        var artist = new Program.Artist();
        var result = artist.ReverseInteger(-2147483648);
        Assert.AreEqual(0, result);
    }

    [Test]
    public void Test_ReverseInteger_1000()
    {
        var artist = new Program.Artist();
        var result = artist.ReverseInteger(1000);
        Assert.AreEqual(1, result);
    }

    [Test]
    public void Test_ReverseInteger_1000000003()
    {
        var artist = new Program.Artist();
        var result = artist.ReverseInteger(1000000003);
        Assert.AreEqual(0, result);
    }

    [Test]
    public void Test_ReverseInteger_1463847412()
    {
        var artist = new Program.Artist();
        var result = artist.ReverseInteger(1463847412);
        Assert.AreEqual(2147483641, result);
    }
}