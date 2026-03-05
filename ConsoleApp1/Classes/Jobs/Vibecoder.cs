using ConsoleApp1.AI_s;

namespace Program;

public class Vibecoder : Jobs
{
    public override string Works()
    {
        AI ai = new AverageAI();
        return ai.Generate(Lang.cSharp);
    }
}