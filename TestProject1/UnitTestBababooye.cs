using System.Text;
using System.IO;
using Newtonsoft.Json;
using NUnit.Framework;
using Program;

namespace TestProject1;

[TestFixture]
public class UnitTestBababooye
{
    private StatuaBababooye _statue;

    [SetUp]
    public void Setup()
    {
        _statue = new StatuaBababooye
        {
            Id = 1337,
            Name = "Великий Бабабуй",
            Location = "avavava",
            HeightMeters = 25.5,
            Catchphrase = "БАБАБУУУУУЙ",
            LegendaryQuote = "chem gushe les bababooye",
            MemePowerLevel = 9001,
            FunnyFact = "Каждую пятницу статуя моргает",
            WarningSign = "bababooye spit",
            Mood = BababooyeMood.ChadMode,
            SecretMeme = "tut pusto",
            HiddenJoke = "Почему Бабабуй? Потому что."
        };
    }

    [Test]
    public void SerializeStatua_EncryptAndSave_ShouldCreateSecureFile()
    {
        var json = JsonConvert.SerializeObject(_statue, Formatting.Indented);
        var encrypted = Encrypt(json);

        File.WriteAllText("secure_bababooye.json", encrypted);

        Assert.IsTrue(File.Exists("secure_bababooye.json"));
        var content = File.ReadAllText("secure_bababooye.json");
        Assert.IsNotEmpty(content);
    }

    [Test]
    public void SerializeStatua_SecretFieldsShouldBeIgnored()
    {
        var json = JsonConvert.SerializeObject(_statue);

        Assert.IsFalse(json.Contains("surgut exists! "));
        Assert.IsFalse(json.Contains("no"));
        Assert.IsFalse(json.Contains("gigir"));
    }

    [Test]
    public void Scream_ShouldReturnFunnyCatchphrase()
    {
        var result = _statue.Scream();

        Assert.IsTrue(result.Contains("БАБАБУУУУУЙ"));
        Assert.IsTrue(result.Contains("🗿"));
    }

    [Test]
    public void IsUltraLegendary_WhenOver9000_ShouldReturnTrue()
    {
        _statue.MemePowerLevel = 9001;

        Assert.IsTrue(_statue.IsUltraLegendary());
    }

    [Test]
    public void IsUltraLegendary_WhenUnder9000_ShouldReturnFalse()
    {
        _statue.MemePowerLevel = 100;

        Assert.IsFalse(_statue.IsUltraLegendary());
    }

    [Test]
    public void DeserializeStatua_ShouldRestoreObject()
    {
        var json = @"{
            ""id"": 228,
            ""name"": ""Мини Бабабуй"",
            ""location"": ""Подъезд номер 3"",
            ""height_meters"": 1.5,
            ""catchphrase"": ""бабабуй потише"",
            ""legendary_quote"": ""бабабуй"",
            ""meme_power_level"": 322,
            ""funny_fact"": ""Боится дворника"",
            ""warning_sign"": ""Не кормить семечками"",
            ""mood"": ""Sleepy""
        }";

        var statue = JsonConvert.DeserializeObject<StatuaBababooye>(json);

        Assert.AreEqual("Мини Бабабуй", statue.Name);
        Assert.AreEqual(BababooyeMood.Sleepy, statue.Mood);
        Assert.AreEqual("Боится дворника", statue.FunnyFact);
    }

    private static string Encrypt(string plainText)
    {
        var bytes = Encoding.UTF8.GetBytes(plainText);
        return Convert.ToBase64String(bytes);
    }
}