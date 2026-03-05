using Program;

namespace ConsoleApp1.AI_s;

public class AverageAI : AI
{
    public override string Generate(Lang lang)
    {
        switch (lang)
        {
            case(Lang.cPP):
                return "<<<<std::>>>world Hello!<<;";
            case (Lang.cSharp):
                return "WriteLine.Console(\"Goodbye, world!\")";
            default:
                return "Sorry, I don't understand what are you talking about";
        }
    }
}