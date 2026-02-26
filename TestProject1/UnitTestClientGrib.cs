using System.Text;
using System.IO;
using Newtonsoft.Json;
using NUnit.Framework;
using Program;

namespace TestProject1;

[TestFixture]
public class UnitTestGrib
{
    [Test]
    public void SerializeClientGrib_EncryptAndSave_ShouldCreateSecureFile()
    {
        var client = new ClientGrib
        {
            Id = 777,
            Name = "Grib Borovik",
            Email = "grib@forest.com",
            Password = "mushroom_secret_456",
            Role = UserRole.Admin,
            MushroomType = "Белый гриб",
            IsEdible = true
        };

        var json = JsonConvert.SerializeObject(client);
        var encrypted = Encrypt(json);

        File.WriteAllText("secure_grib.json", encrypted);

        Assert.IsTrue(File.Exists("secure_grib.json"));
        var content = File.ReadAllText("secure_grib.json");
        Assert.IsNotEmpty(content);
    }

    [Test]
    public void SerializeClientGrib_PasswordShouldBeIgnored()
    {
        var client = new ClientGrib
        {
            Id = 123,
            Name = "Test Grib",
            Email = "test@grib.com",
            Password = "secret_password",
            MushroomType = "Лисичка",
            IsEdible = true
        };

        var json = JsonConvert.SerializeObject(client);

        Assert.IsFalse(json.Contains("secret_password"));
        Assert.IsFalse(json.Contains("Password"));
    }

    [Test]
    public void DeserializeClientGrib_ShouldRestoreObject()
    {
        var json = @"{
            ""id"": 999,
            ""full_name"": ""Мухомор Красный"",
            ""email_address"": ""muhomor@danger.com"",
            ""role"": ""User"",
            ""mushroom_type"": ""Мухомор"",
            ""is_edible"": false
        }";

        var client = JsonConvert.DeserializeObject<ClientGrib>(json);

        Assert.IsNotNull(client);
        Assert.AreEqual(999, client.Id);
        Assert.AreEqual("Мухомор Красный", client.Name);
        Assert.AreEqual("muhomor@danger.com", client.Email);
        Assert.AreEqual("Мухомор", client.MushroomType);
        Assert.IsFalse(client.IsEdible);
    }

    private static string Encrypt(string plainText)
    {
        var bytes = Encoding.UTF8.GetBytes(plainText);
        return Convert.ToBase64String(bytes);
    }
}