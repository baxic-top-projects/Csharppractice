using Newtonsoft.Json;

namespace Program;

public class StatuaBababooye
{
    [JsonProperty("id")]
    public int Id { get; set; }

    [JsonProperty("name")]
    public string Name { get; set; }

    [JsonProperty("location")]
    public string Location { get; set; }

    [JsonProperty("height_meters")]
    public double HeightMeters { get; set; }

    [JsonProperty("catchphrase")]
    public string Catchphrase { get; set; }

    [JsonProperty("legendary_quote")]
    public string LegendaryQuote { get; set; }

    [JsonProperty("meme_power_level")]
    public int MemePowerLevel { get; set; }

    [JsonProperty("funny_fact")]
    public string FunnyFact { get; set; }

    [JsonProperty("warning_sign")]
    public string WarningSign { get; set; }

    [JsonProperty("mood")]
    public BababooyeMood Mood { get; set; }

    [JsonIgnore]
    public string SecretMeme { get; set; }

    [JsonIgnore]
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

