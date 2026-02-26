using System.Text;
using Newtonsoft.Json;
using Program;

namespace TestProject1;

[TestFixture]
public class UnitTestClientLapin
{
    [Test]
    public void Exist_ReturnsExpectedString()
    {
        var client = new ClientLapin();
        client.Id = 1;
        client.PayCard = "1234-5678-9012-3456";
        client.Name = "name";
        client.Login = "login";
        client.OrderDate = DateOnly.FromDateTime(DateTime.Now);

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
