using System.Text;
using Newtonsoft.Json;
using Program;

namespace TestProject1;

[TestFixture]
public class UnitTestClientPavel
{
    [Test]
    public void Exist_ReturnsExpectedString()
    {
        var client = new PavelClient();
        client.Id = 1;
        client.Email = "pavel_g@example.net";
        client.Password = "pavel2001";
        client.Name = "Pavel Gorodcov";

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