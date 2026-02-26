using System.Text;
using Newtonsoft.Json;
using Program;

namespace TestProject2;

[TestFixture]
public class NewClientTests
{
    [Test]
    public void Serialize_NewClient_ReturnsCorrectJson()
    {
        // Arrange
        var newClient = new NewClient();
        newClient.UserId = 100;
        newClient.Username = "john_doe";
        newClient.ContactEmail = "john@example.com";
        newClient.TempPassword = "temporary123";
        newClient.Status = UserStatus.Active;

        // Act
        var json = JsonConvert.SerializeObject(newClient);
        var encrypted = SimpleEncrypt(json);

        File.WriteAllText("newclient.dat", encrypted);

        // Assert
        var decrypted = SimpleDecrypt(encrypted);
        var deserialized = JsonConvert.DeserializeObject<NewClient>(decrypted);
        
        Assert.Multiple(() =>
        {
            Assert.That(deserialized.UserId, Is.EqualTo(100));
            Assert.That(deserialized.Username, Is.EqualTo("john_doe"));
            Assert.That(deserialized.ContactEmail, Is.EqualTo("john@example.com"));
            Assert.That(deserialized.TempPassword, Is.Null);
            Assert.That(deserialized.Status, Is.EqualTo(UserStatus.Active));
        });
    }

    [Test]
    public void Serialize_NewClientWithoutEmail_StillWorks()
    {
        // Arrange
        var newClient = new NewClient();
        newClient.UserId = 101;
        newClient.Username = "jane_doe";
        newClient.TempPassword = "temp456";
        newClient.Status = UserStatus.Pending;

        // Act
        var json = JsonConvert.SerializeObject(newClient);
        var encrypted = SimpleEncrypt(json);

        File.WriteAllText("newclient2.dat", encrypted);

        // Assert
        var decrypted = SimpleDecrypt(encrypted);
        var deserialized = JsonConvert.DeserializeObject<NewClient>(decrypted);
        
        Assert.That(deserialized.ContactEmail, Is.Null);
        Assert.That(deserialized.Username, Is.EqualTo("jane_doe"));
    }

    private static string SimpleEncrypt(string plainText)
    {
        var bytes = Encoding.UTF8.GetBytes(plainText);
        return Convert.ToBase64String(bytes);
    }

    private static string SimpleDecrypt(string encryptedText)
    {
        var bytes = Convert.FromBase64String(encryptedText);
        return Encoding.UTF8.GetString(bytes);
    }
}