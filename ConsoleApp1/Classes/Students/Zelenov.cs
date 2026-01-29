namespace Program;
public class Zelenov : Student
{
    public Object obj0 { get; private set; }
    public Object obj1 { get; private set; }
    public Zelenov(Object obj0, Object obj1)
    {
        this.obj0 = obj0;
        this.obj1 = obj1;
    }
    public override string Run()
    {
        return "jj";
    }
    public string Name = "Georg";
    public void Answer()
    {
        if (this.Name == "Georg")
        {
            Console.WriteLine("Am real Georg 1000%");
        }
    }
}