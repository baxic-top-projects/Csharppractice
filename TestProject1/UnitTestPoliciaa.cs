
namespace TestProject1;
using Program;

public class UnitTestPoliciaa
{
    [Test]
    public void WorksTest()
    {
        Policia policia = new Policia();
        string result = policia.Works();
        if (result == "Police , pamagiteeee aaa")
        {
            Console.WriteLine("Good job!");
        }
        else
        {
            Console.WriteLine("You're fired!");
        }
    }

    [Test]
    public void MyAtoiapolicePositiveNumberTest()
    {
        Policia policia = new Policia();
        int result = policia.MyAtoiapolice("123");
        if (result == 123)
        {
            Console.WriteLine("Good job!");
        }
        else
        {
            Console.WriteLine("You're fired!");
        }
    }

    [Test]
    public void MyAtoiapoliceNegativeNumberTest()
    {
        Policia policia = new Policia();
        int result = policia.MyAtoiapolice("-456");
        if (result == -456)
        {
            Console.WriteLine("Good job!");
        }
        else
        {
            Console.WriteLine("You're fired!");
        }
    }

    [Test]
    public void MyAtoiapoliceWithWhitespaceTest()
    {
        Policia policia = new Policia();
        int result = policia.MyAtoiapolice("   789");
        if (result == 789)
        {
            Console.WriteLine("Good job!");
        }
        else
        {
            Console.WriteLine("You're fired!");
        }
    }

    [Test]
    public void MyAtoiapoliceEmptyStringTest()
    {
        Policia policia = new Policia();
        int result = policia.MyAtoiapolice("");
        if (result == 0)
        {
            Console.WriteLine("Good job!");
        }
        else
        {
            Console.WriteLine("You're fired!");
        }
    }

    [Test]
    public void MyAtoiapoliceZeroReturnsSixTest()
    {
        Policia policia = new Policia();
        int result = policia.MyAtoiapolice("0");
        if (result == 6)
        {
            Console.WriteLine("Good job!");
        }
        else
        {
            Console.WriteLine("You're fired!");
        }
    }

    [Test]
    public void MyAtoiapoliceOverflowPositiveTest()
    {
        Policia policia = new Policia();
        int result = policia.MyAtoiapolice("99999999999999");
        if (result == int.MaxValue)
        {
            Console.WriteLine("Good job!");
        }
        else
        {
            Console.WriteLine("You're fired!");
        }
    }

    [Test]
    public void MyAtoiapoliceOverflowNegativeTest()
    {
        Policia policia = new Policia();
        int result = policia.MyAtoiapolice("-99999999999999");
        if (result == int.MinValue)
        {
            Console.WriteLine("Good job!");
        }
        else
        {
            Console.WriteLine("You're fired!");
        }
    }

    [Test]
    public void MyAtoiapoliceNumberWithLettersTest()
    {
        Policia policia = new Policia();
        int result = policia.MyAtoiapolice("123abc");
        if (result == 123)
        {
            Console.WriteLine("Good job!");
        }
        else
        {
            Console.WriteLine("You're fired!");
        }
    }

    [Test]
    public void MyAtoiapoliceOnlyLettersTest()
    {
        Policia policia = new Policia();
        int result = policia.MyAtoiapolice("abc");
        if (result == 6)
        {
            Console.WriteLine("Good job!");
        }
        else
        {
            Console.WriteLine("You're fired!");
        }
    }
}