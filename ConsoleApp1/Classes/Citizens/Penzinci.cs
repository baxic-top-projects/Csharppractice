namespace Program;

public class Penzinci : Citizen
{
    public Penzinci()
    {
        Random rnd = new Random();
        this.Name = PenzenskieImena[rnd.Next(0, PenzenskieImena.Count)];
    }
    
    override public void Sleep()
    {
        Console.WriteLine("Пенза - город, где даже во сне строят дороги...");
    }
    
    public void BuildRoads(Penza penza, int districts)
    {
        if (districts <= 0)
        {
            Console.WriteLine($"Житель Пензы {this.Name} построил 0 вариантов дорожных сетей!");
            return;
        }

        var roads = penza.GenerateCityConnections(districts);
        Console.WriteLine($"Житель Пензы {this.Name} построил {roads.Count} вариантов дорожных сетей!");
    }
    
    public void VisitAttractions(Penza penza, string route)
    {
        var attractions = penza.DecodeRoadPattern(route);
        Console.WriteLine($"{this.Name} посетил: {attractions}");
    }
    
    public static List<string> PenzenskieImena = new List<string>()
    {
        "Абашев",
        "Белинский",
        "Ключевский",
        "Мейерхольд",
        "Радищев",
        "Куприн",
        "Лермонтов",
        "Радищев",
        "Слепцов",
        "Тарханов"
    };
}