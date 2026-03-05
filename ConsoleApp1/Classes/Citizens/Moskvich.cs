namespace Program;

public class Moskvich : Citizen
{
    public Moskvich()
    {
        Random rnd = new Random();
        this.Name = MoskovskieImena[rnd.Next(0, MoskovskieImena.Count)];
    }
    
    public override void Sleep()
    {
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