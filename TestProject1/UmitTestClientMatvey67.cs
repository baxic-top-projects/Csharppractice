using System.Text;
using Newtonsoft.Json;
using Program;

namespace TestProject1;

[TestFixture]
public class UnitTestClientMatvey67
{
    [Test]
    public void Exist_ReturnsExpectedString()
    {
        var client = new ClientMatvey();
        client.Id = 1;
        client.Email = "matvey@example.net";
        client.Password = "matvey2001";
        client.Name = "Matvey Egorov";

        var json = JsonConvert.SerializeObject(client);
        var encrypted = Encrypt(json);

        File.WriteAllText("secure.json", encrypted);
    }

    private static string Encrypt(string plainText)
    {
        var bytes = Encoding.UTF8.GetBytes(plainText);
        return Convert.ToBase64String(bytes);
    }
}