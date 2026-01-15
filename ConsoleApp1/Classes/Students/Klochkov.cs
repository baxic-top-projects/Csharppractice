namespace Program;

public enum lang
{
    cSharp,
    JavaScript,
    Python,
    cPP
}

public class Klochkov : Student
{
    public override void Run()
    {
        Console.WriteLine("Klochkov is running...");
    }

    public string Code(lang codeLang)
    {
        switch (codeLang)
        {
            case (lang.cSharp):
                return "Console.WriteLine(\"Hello World!\");";
            case (lang.JavaScript):
                return "console.log(\"Hello World!\");";
            case (lang.Python):
                return "print(\"Hello World!\")";
            case (lang.cPP):
                return "std::cout << \"Hello World!\" << std::endl;";
            default:
                return "unknown language";
        }
    }

    public Klochkov(lang language)
    {
        Console.WriteLine(Code(language));
    }
}