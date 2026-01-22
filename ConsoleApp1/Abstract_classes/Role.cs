namespace Program;

public abstract class Role : IHuman
{
    public abstract Lang ChooseLang();
    
    public abstract void Run();
}