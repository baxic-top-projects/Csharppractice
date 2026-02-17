namespace Program;

public class Piterburzhec : Citizen
{
    public Piterburzhec()
    {
        Random rnd = new Random();
        this.Name = PiterburskieImena[rnd.Next(0, PiterburskieImena.Count)];
    }
    
    override public void Sleep()
    {
        Console.WriteLine("Питер - культурная столица");
    }
    
    public static List<string> PiterburskieImena = new List<string>()
    {
        "Александр",
        "Екатерина",
        "Петр",
        "Мария",
        "Николай"
    };
}