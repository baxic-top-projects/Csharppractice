using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Program;

[JsonObject(MemberSerialization.OptIn)]
public class StatuaBababooye
{
    [JsonProperty("id")]
    public int Id { get; set; }

    [JsonProperty("Bababooye")]
    public string Name { get; set; }

    [JsonProperty("Ostrov Einshteina , fizika")]
    [JsonRequired]
    public string Location { get; set; }

    [JsonProperty("200")]
    public double HeightMeters { get; set; }

    [JsonProperty("artur")]
    public string Catchphrase { get; set; }

    [JsonProperty("fog is coming for you")]
    public string LegendaryQuote { get; set; }

    [JsonProperty("Macdonalds Lover")]
    public int MemePowerLevel { get; set; }

    [JsonProperty("privet artur")]
    public string FunnyFact { get; set; }

    [JsonProperty("warning_sign")]
    public string WarningSign { get; set; }

    [JsonProperty("mood")]
    [JsonConverter(typeof(StringEnumConverter))]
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




public enum BababooyeMood
{
    Chill,
    Angry,
    Confused,
    Legendary,
    Sleepy,
    ChadMode
}