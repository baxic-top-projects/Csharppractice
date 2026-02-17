namespace Program;

public class Moskvich : Citizen
{
    public Moskvich()
    {
        Random rnd = new Random();
        this.Name = MoskovskieImena[rnd.Next(0, MoskovskieImena.Count)];
    }
    
    override public void Sleep()
    {
        Console.WriteLine("Москва - не спит никогда");
    }
    
    public static List<string> MoskovskieImena = new List<string>()
    {
        "Дмитрий",
        "Анна",
        "Иван",
        "Елена",
        "Сергей",
        "Ольга",
        "Михаил"
    };
}