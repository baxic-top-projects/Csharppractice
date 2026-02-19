namespace Program;

public class Gorohovec : Citizen
{
    public Gorohovec()
    {
        Random rnd = new Random();
        this.Name = GorohovecImena[rnd.Next(0, GorohovecImena.Count)].ToString();
    }
    
    public override void Sleep()
    {
        Console.WriteLine("Сургута не существет");
    }
    
    public static List<string>GorohovecImena= new List<string>()
    {
        "noname",
        "Hto-to2",
        "chel",
        "chel2",
    };
}
