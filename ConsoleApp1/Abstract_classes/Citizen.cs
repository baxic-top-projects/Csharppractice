namespace Program;

public abstract class Citizen
{
    public abstract void Sleep();
    public string Name { get; set; }
    public bool Alive { get; set; }
}