namespace Program;

public class StatuaBababooye
{
    public int Id { get; set; }

    public string Name { get; set; }

    public string Location { get; set; }

    public double HeightMeters { get; set; }

    public string Catchphrase { get; set; }

    public string LegendaryQuote { get; set; }

    public int MemePowerLevel { get; set; }

    public string FunnyFact { get; set; }

    public string WarningSign { get; set; }

    public BababooyeMood Mood { get; set; }

    public string SecretMeme { get; set; }

    public string HiddenJoke { get; set; }

    public string Scream()
    {
        return $"🗿 {Name} кричит: {Catchphrase}!!!";
    }

    public bool IsUltraLegendary()
    {
        return MemePowerLevel > 9000;
    }
}

