namespace Program;

public class Kazanec : Citizen
{
    public Kazanec()
    {
        Random rnd = new Random();
        this.Name = TatarskieImena[rnd.Next(0, TatarskieImena.Count)];
    }
    
    public override void Sleep()
    {
    }
    
    public static List<string> TatarskieImena = new List<string>()
    {
        "Марат",
        "Алия",
        "Ренат",
        "Лейла",
        "Булат",
        "Гузель",
        "Рамиль"
    };
}