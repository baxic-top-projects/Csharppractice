namespace Program;

public class Penzinec : Citizen
{
    public Penzinec()
    {
        Random rnd = new Random();
        this.Name = PenzenskieImena[rnd.Next(0, PenzenskieImena.Count)];
    }
    
    public override void Sleep()
    {
    }

    public void BuildRoads(Penza penza, int districts)
    {
        if (districts <= 0)
        {
            return;
        }

        var roads = penza.GenerateCityConnections(districts);
    }

    public void VisitAttractions(Penza penza, string route)
    {
        var attractions = penza.DecodeRoadPattern(route);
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