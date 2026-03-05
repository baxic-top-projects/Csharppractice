using NUnit.Framework.Internal;

namespace TestProject1;
using Program;

public class UnitTestCoders
{
    [Test]
    public void VibecoderTest()
    {
        Vibecoder vibecoder = new Vibecoder();
        string python_code = vibecoder.Works();
        if (python_code == "Console.WriteLine(\"Hello world!\");")
        {
            Console.WriteLine("Good job!");
        }
        else
        {
            Console.WriteLine("You're fired!");
        }
    }
    
    [Test]
    public void CoderTest()
    {
        Coder coder = new Coder();
        string python_code = coder.Works();
        if (python_code == "Console.WriteLine(\"Hello world!\");")
        {
            Console.WriteLine("Good job!");
        }
        else
        {
            Console.WriteLine("You're fired!");
        }
    }
}