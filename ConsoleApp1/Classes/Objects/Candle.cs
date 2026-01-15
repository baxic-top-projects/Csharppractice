namespace Program;

public class Candle : Object
{
    public Object obj2 { get; private set; }
    
    public override void Stand()
    {
        Console.WriteLine("Taible Stand");
    }

    public void Run()
    {
        Console.WriteLine("going...");
    }
}