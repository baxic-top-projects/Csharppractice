namespace Program;

public class Candle : Object
{
    public Object obj2 { get; private set; }
    
    public override double Stand()
    {
        Console.WriteLine("Taible Stand");
        return 0;
    }

    public void Run()
    {
        Console.WriteLine("going...");
    }
}