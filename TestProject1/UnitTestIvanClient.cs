using System.Text;
using Newtonsoft.Json;
using Program;

namespace TestProject1;

[TestFixture]
public class UnitTestIvan
{
    [Test]
    public void Exist_ReturnsExpectedString()
    {
        var ivan = new ClientIvan();
        ivan.Id = 1;
        ivan.Email = "ivan@example.net";
        ivan.SecretKey = "mySecretKey123";
        ivan.Name = "Ivan Petrov";
        ivan.Role = UserRole.Admin;

        var json = JsonConvert.SerializeObject(ivan);
        var encrypted = Encrypt(json);

        File.WriteAllText("ivan_client.json", encrypted);
    }

    private static string Encrypt(string plainText)
    {
        var bytes = Encoding.UTF8.GetBytes(plainText);
        return Convert.ToBase64String(bytes);
    }
}

