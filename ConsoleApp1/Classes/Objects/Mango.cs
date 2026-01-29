namespace Program;

public class Mango : Object
{
    public Object obj2 { get; private set; }
    
    public int x { get; private set; }
    public int y { get; private set; }
    public override int Stand()
    {
        Console.WriteLine(obj2);
        return 1;
    }

    
    public object Size(int i)
    {
        throw new NotImplementedException();
    }
    public void Run()
    { 
        Console.WriteLine("Mango can`t run.");
    }
}