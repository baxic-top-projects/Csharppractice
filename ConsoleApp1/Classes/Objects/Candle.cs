namespace Program;

public class Candle : Object
{
    public Object obj2 { get; private set; }
    
    public override int Stand()
    {
        return 0;
    }

    public void Run()
    {
        Console.WriteLine("going...");
    }
}