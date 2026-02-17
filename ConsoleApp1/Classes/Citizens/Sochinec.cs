namespace Program;

public class Sochinec : Citizen
{
    public Sochinec()
    {
        Random rnd = new Random();
        this.Name = SochinskieImena[rnd.Next(0, SochinskieImena.Count)].ToString();
    }
    
    override public void Sleep()
    {
        Console.WriteLine("Сочинцы спят");
    }
    
    public static List<string> SochinskieImena = new List<string>()
    {
        "Петя Петров",
        "Басков",
        "Алеша Попович",
        "Путин",
        "Василий Шуйский"
    };
}