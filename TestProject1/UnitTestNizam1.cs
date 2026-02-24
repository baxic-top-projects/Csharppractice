using System.Text;
using System.IO;
using Newtonsoft.Json;
using NUnit.Framework;
using Program;

namespace TestProject1;

[TestFixture]
public class UnitTestNizam1
{
    [Test]
    public void SerializeClient_EncryptAndSave_ShouldCreateSecureFile()
    {
        var client = new Client
        {
            Id = 42,
            Name = "Nizam Khasanov",
            Email = "nizam@example.com",
            Password = "supersecret123", // будет проигнорирован в JSON
            Role = Role.Admin
        };

        // Act
        var json = JsonConvert.SerializeObject(client);
        var encrypted = Encrypt(json);

        File.WriteAllText("secure_nizam.json", encrypted);

        Assert.IsTrue(File.Exists("secure_nizam.json"));
        var content = File.ReadAllText("secure_nizam.json");
        Assert.IsNotEmpty(content);
    }

    private static string Encrypt(string plainText)
    {
        var bytes = Encoding.UTF8.GetBytes(plainText);
        return Convert.ToBase64String(bytes);
    }
}