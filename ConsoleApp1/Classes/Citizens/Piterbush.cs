namespace Program;

public class Piterbush : Citizen
{
    public Piterbush()
    {
        Random rnd = new Random();
        this.Name = PiterImena[rnd.Next(0, PiterImena.Count)].ToString();
    }
    
    public override void Sleep()
    {
        Console.WriteLine("Сургута не существет");
    }
    
    public static List<string> PiterImena = new List<string>()
    {
        "Negr",
        "Hto-to",
        "chel",
        "randomnui chel",
        "proba"
    };
}