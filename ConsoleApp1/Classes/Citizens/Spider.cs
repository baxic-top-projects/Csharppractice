namespace Program;

public class Spider : Citizen
{
    public Spider()
    {
        Random rnd = new Random();
        this.Name = ImenaPauchnostey[rnd.Next(0, ImenaPauchnostey.Count)].ToString();
    }
    
    public override void Sleep()
    {
        Console.WriteLine("Паучность заснула...");
    }

    public static List<string> ImenaPauchnostey = new List<string>()
    {
        "Паук Паукович",
        "Гриша",
        "Котак Бас",
        "Мистер Паучный",
        "Меллстрой"
    };
}