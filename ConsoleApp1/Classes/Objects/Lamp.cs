namespace Program;

public class Lamp : Object
{
    public Object obj2 { get; private set; }

    public override void Stand()
    {
        Console.WriteLine("Taible Stand");
    }

    public void Run()
    {
        Console.WriteLine("Taible Run");
    }
}