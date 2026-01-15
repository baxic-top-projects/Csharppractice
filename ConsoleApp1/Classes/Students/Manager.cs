namespace Program;

public class Manager : Role
{
    public override Lang ChooseLang()
    {
        return Lang.JavaScript;
    }

    public override void Run()
    {
        Console.WriteLine("English");
    }
}