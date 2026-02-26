using System.Text;
using Newtonsoft.Json;
using Program;

namespace TestProject1;

[TestFixture]
public class UnitTestClientAzumi
{
    [Test]
    public void Exist_ReturnsExpectedString()
    {
        var client = new ClientAzumi();
        client.Id = 1;
        client.SupplierEmail = "supplier@example.net";
        client.Name = "Product Name";
        client.Price = 99.99m;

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
