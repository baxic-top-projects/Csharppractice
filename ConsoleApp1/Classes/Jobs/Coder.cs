using System.Text;

namespace Program;

public class Coder : Jobs
{
    private Dictionary<Lang, string> knowledge = new Dictionary<Lang, string>()
    {
        [Lang.Python] = "print(\"place to write\")",
        [Lang.cPP] = "std::cout << \"place to write\" << std:endl);",
        [Lang.cSharp] = "Console.WriteLine(\"place to write\");",
        [Lang.JavaScript] = "console.log(\"place to write\");"
    };
    public override string Works()
    {
        string preResult = knowledge[Lang.cSharp];
        string result = preResult.Replace("place to write", "Hello world!");
        return result;
    }
}