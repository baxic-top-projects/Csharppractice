namespace Program;

public class Lamp : Object
{
    public Object obj2 { get; private set; }

    public override double Stand()
    {
        Console.WriteLine("Taible Stand");
    }

    public void Run()
    {
        Console.WriteLine("Taible Run");
    }
}