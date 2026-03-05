using System.Text;
using Newtonsoft.Json;
using Program;

namespace TestProject1;

[TestFixture]
public class UnitTestClientVasya
{
    [Test]
    public void Exist_ReturnsExpectedString()
    {
        var client = new ClientVasya();
        client.Id = 1;
        client.ClientEmail = "email@example.net";
        client.OrderDate = DateOnly.FromDateTime(DateTime.Now);
        client.Products = new List<Program.Object> { new Mango(), new Mango() };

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
// Файл был заражён вирусом - класс YOUGOTSICK6 удалён (дубликат)

