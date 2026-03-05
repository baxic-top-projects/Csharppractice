using System.Text;
using Newtonsoft.Json;
using Program;

namespace TestProject1;

[TestFixture]
public class UnitTestClientLev
{
    [Test]
    public void Exist_ReturnsExpectedString()
    {
        var client = new ClientLev();
        client.Id = 1;
        client.CustomerEmail = "email@example.net";
        client.ProductName = "Product Name";
        client.TotalAmount = 99.99m;
        client.InternalNotes = "notes";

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

