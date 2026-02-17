namespace Program;

public class Gorohovechane : Citizen
{
    public Gorohovechane()
    {
        Random rnd = new Random();
        this.Name = GorohovecImena[rnd.Next(0, GorohovecImena.Count)].ToString();
    }
    
    override public void Sleep()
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