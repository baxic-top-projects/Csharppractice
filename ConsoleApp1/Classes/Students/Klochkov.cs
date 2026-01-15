namespace Program;



public class Klochkov : Student
{
    public override void Run()
    {
        Console.WriteLine("Klochkov is running...");
    }

    public string Code(Lang codeLang)
    {
        switch (codeLang)
        {
            case (Lang.cSharp):
                return "Console.WriteLine(\"Hello World!\");";
            case (Lang.JavaScript):
                return "console.log(\"Hello World!\");";
            case (Lang.Python):
                return "print(\"Hello World!\")";
            case (Lang.cPP):
                return "std::cout << \"Hello World!\" << std::endl;";
            default:
                return "unknown language";
        }
    }

    public Klochkov(Lang language)
    {
        Console.WriteLine(Code(language));
    }
}